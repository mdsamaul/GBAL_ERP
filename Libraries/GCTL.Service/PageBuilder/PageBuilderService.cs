using System.Data;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GCTL.Core.ViewModels.PageBuilder;
using GCTL.Data.Context;
using GCTL.Data.DapperContext;
using GCTL.Data.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GCTL.Service.PageBuilder;

public class PageBuilderService : IPageBuilderService
{
    private static readonly Regex SafeIdentifier = new(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private static readonly HashSet<string> AllowedSqlTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "nvarchar(50)", "nvarchar(100)", "nvarchar(150)", "nvarchar(250)",
        "nvarchar(500)", "nvarchar(max)", "int", "decimal(18,2)", "bit", "datetime"
    };

    private readonly DapperContext _dapperContext;
    private readonly GctlHrmContext _context;

    public PageBuilderService(DapperContext dapperContext, GctlHrmContext context)
    {
        _dapperContext = dapperContext;
        _context = context;
    }

    public async Task<List<string>> GetDatabaseTablesAsync()
    {
        var tables = new List<string>();
        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();
            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME";
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }
        }
        return tables;
    }

    public async Task<List<PageTableInfoDto>> GetDatabaseTablesWithScreenStatusAsync(string contentRootPath)
    {
        var result = new List<PageTableInfoDto>();
        var rawTables = new List<(string Name, int ColCount)>();

        using (var conn = _dapperContext.CreateConnection())
        {
            if (conn is SqlConnection sqlConn)
            {
                await sqlConn.OpenAsync();
                using var cmd = sqlConn.CreateCommand();
                cmd.CommandText = @"
                    SELECT t.TABLE_NAME, COUNT(c.COLUMN_NAME) AS ColCount
                    FROM INFORMATION_SCHEMA.TABLES t
                    LEFT JOIN INFORMATION_SCHEMA.COLUMNS c ON t.TABLE_NAME = c.TABLE_NAME AND t.TABLE_SCHEMA = c.TABLE_SCHEMA
                    WHERE t.TABLE_TYPE = 'BASE TABLE'
                    GROUP BY t.TABLE_NAME
                    ORDER BY t.TABLE_NAME";
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    rawTables.Add((reader.GetString(0), reader.IsDBNull(1) ? 0 : reader.GetInt32(1)));
                }
            }
        }

        // Gather existing controllers & menus to detect which tables already have screens
        var menuControllers = await _context.CoreMenuTabs
            .AsNoTracking()
            .Where(m => !string.IsNullOrWhiteSpace(m.ControllerName))
            .Select(m => new { Controller = m.ControllerName!.Trim(), Title = m.Title.Trim() })
            .ToListAsync();

        var existingControllers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var ctrlDir = Path.Combine(contentRootPath, "Controllers");
        if (Directory.Exists(ctrlDir))
        {
            foreach (var file in Directory.GetFiles(ctrlDir, "*Controller.cs"))
            {
                var ctrlName = Path.GetFileNameWithoutExtension(file);
                if (ctrlName.EndsWith("Controller", StringComparison.OrdinalIgnoreCase))
                {
                    ctrlName = ctrlName[..^"Controller".Length];
                }
                var menuTitle = menuControllers.FirstOrDefault(m => string.Equals(m.Controller, ctrlName, StringComparison.OrdinalIgnoreCase))?.Title;
                existingControllers[ctrlName] = string.IsNullOrWhiteSpace(menuTitle) ? ctrlName : menuTitle;
            }
        }

        // Known table -> controller mappings + normalized matching
        var knownMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Core_Company"] = "Companies",
            ["Core_UserInfo"] = "UserAccess",
            ["Core_MenuTab"] = "MenuTab",
            ["Core_MenuTab2"] = "MenuTab",
            ["Core_AccessCode"] = "MenuTab",
            ["HRM_Employee"] = "HrmEmployee",
            ["HRM_Employee2"] = "HrmEmployee",
            ["Core_Notice"] = "ManageNoticeEntry",
            ["ManageNotice"] = "ManageNoticeEntry",
            ["Core_UserLog"] = "UserLog"
        };

        foreach (var (tableName, colCount) in rawTables)
        {
            bool hasScreen = false;
            string? screenName = null;

            if (knownMappings.TryGetValue(tableName, out var mappedCtrl) && existingControllers.TryGetValue(mappedCtrl, out var mappedTitle))
            {
                hasScreen = true;
                screenName = mappedTitle;
            }
            else
            {
                var normalizedTable = tableName.Replace("_", string.Empty);
                var strippedTable = tableName.Contains('_') ? tableName[(tableName.LastIndexOf('_') + 1)..] : tableName;

                foreach (var kv in existingControllers)
                {
                    if (string.Equals(kv.Key, tableName, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(kv.Key, normalizedTable, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(kv.Key, strippedTable, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(kv.Key, strippedTable + "s", StringComparison.OrdinalIgnoreCase))
                    {
                        hasScreen = true;
                        screenName = kv.Value;
                        break;
                    }
                }
            }

            result.Add(new PageTableInfoDto
            {
                TableName = tableName,
                HasScreen = hasScreen,
                ScreenName = screenName,
                ColumnCount = colCount
            });
        }

        return result;
    }

    public async Task<List<string>> GetTableColumnsAsync(string tableName)
    {
        var columns = new List<string>();
        if (!IsValidIdentifier(tableName))
        {
            return columns;
        }

        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();
            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @TableName ORDER BY ORDINAL_POSITION";
            cmd.Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 128) { Value = tableName });
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                columns.Add(reader.GetString(0));
            }
        }
        return columns;
    }

    public async Task<(string PrimaryKey, List<PageFieldDto> Fields)> GetTableSchemaAsync(string tableName)
    {
        var fields = new List<PageFieldDto>();
        var primaryKey = "AutoId";
        if (!IsValidIdentifier(tableName))
        {
            return (primaryKey, fields);
        }

        var auditCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LUser", "LDate", "LIP", "LMAC", "ModifyDate"
        };

        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();

            using (var pkCmd = sqlConn.CreateCommand())
            {
                pkCmd.CommandText = @"
                    SELECT TOP 1 k.COLUMN_NAME
                    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS t
                    JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE k
                      ON t.CONSTRAINT_NAME = k.CONSTRAINT_NAME AND t.TABLE_NAME = k.TABLE_NAME
                    WHERE t.CONSTRAINT_TYPE = 'PRIMARY KEY' AND t.TABLE_NAME = @TableName
                    ORDER BY k.ORDINAL_POSITION";
                pkCmd.Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 128) { Value = tableName });
                var pkObj = await pkCmd.ExecuteScalarAsync();
                if (pkObj is string pkStr && !string.IsNullOrWhiteSpace(pkStr))
                {
                    primaryKey = pkStr;
                }
            }

            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = @"
                SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, NUMERIC_PRECISION, NUMERIC_SCALE, IS_NULLABLE,
                       COLUMNPROPERTY(OBJECT_ID(@TableName), COLUMN_NAME, 'IsIdentity') AS IsIdentity
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @TableName
                ORDER BY ORDINAL_POSITION";
            cmd.Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 128) { Value = tableName });

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var colName = reader.GetString(0);
                var isIdentity = !reader.IsDBNull(6) && reader.GetInt32(6) == 1;
                if (isIdentity || string.Equals(colName, primaryKey, StringComparison.OrdinalIgnoreCase) || auditCols.Contains(colName))
                    continue;

                var dataType = reader.GetString(1).ToLowerInvariant();
                var maxLen = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);
                var scale = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4);
                var isNullable = string.Equals(reader.GetString(5), "YES", StringComparison.OrdinalIgnoreCase);

                var (sqlType, inputType) = dataType switch
                {
                    "int" or "bigint" or "smallint" or "tinyint" => ("int", "Number"),
                    "decimal" or "numeric" when scale == 0 => ("int", "Number"),
                    "decimal" or "numeric" or "money" or "float" => ("decimal(18,2)", "Decimal"),
                    "bit" => ("bit", "Checkbox"),
                    "datetime" or "datetime2" or "date" or "smalldatetime" => ("datetime", "Date"),
                    _ when maxLen == -1 || maxLen > 500 => ("nvarchar(max)", "Text"),
                    _ when maxLen <= 50 => ("nvarchar(50)", "Text"),
                    _ when maxLen <= 150 => ("nvarchar(150)", "Text"),
                    _ => ("nvarchar(500)", "Text")
                };

                var isTextarea = inputType == "Text" && (sqlType == "nvarchar(max)" || sqlType == "nvarchar(500)");
                if (isTextarea) inputType = "TextArea";

                fields.Add(new PageFieldDto
                {
                    ColumnName = colName,
                    Label = Regex.Replace(colName, "([a-z])([A-Z])", "$1 $2"),
                    SqlType = sqlType,
                    InputType = inputType,
                    IsRequired = !isNullable,
                    ShowInGrid = true,
                    IsSearchable = inputType == "Text" || inputType == "TextArea",
                    IsSortable = true,
                    ColWidth = isTextarea ? 12 : 6,
                    HeightPx = isTextarea ? 84 : 36,
                    ShowQuickAddPlus = inputType == "SingleDropdown" || inputType == "MultiDropdown"
                });
            }
        }

        return (primaryKey, fields);
    }

    public async Task<List<(string MenuId, string Title)>> GetParentMenusAsync()
    {
        var items = await _context.CoreMenuTabs
            .AsNoTracking()
            .Where(m => m.IsActive && string.IsNullOrEmpty(m.ControllerName))
            .OrderBy(m => m.OrderBy)
            .Select(m => new { m.MenuId, m.Title })
            .ToListAsync();

        return items
            .Where(x => !string.IsNullOrWhiteSpace(x.MenuId))
            .Select(x => (x.MenuId!, x.Title))
            .ToList();
    }

    public async Task<PageGenerateResultDto> GenerateAsync(
        PageDefinitionDto definition,
        string contentRootPath,
        bool allowWriteAndSql)
    {
        if (!IsValidIdentifier(definition.ModuleName))
            return Fail("Module Name must start with a letter/underscore and contain only letters, digits, or underscores.");

        if (!IsValidIdentifier(definition.TableName))
            return Fail("Table Name must be a valid SQL identifier.");

        var pk = string.IsNullOrWhiteSpace(definition.PrimaryKeyColumn) ? "AutoId" : definition.PrimaryKeyColumn.Trim();
        if (!IsValidIdentifier(pk))
            return Fail("Primary Key Column must be a valid SQL identifier.");

        if (definition.Fields.Count == 0)
            return Fail("Add at least one field to generate the Page.");

        foreach (var field in definition.Fields)
        {
            if (!IsValidIdentifier(field.ColumnName))
                return Fail($"Invalid column name: {field.ColumnName}");
            if (!AllowedSqlTypes.Contains(field.SqlType))
                return Fail($"Unsupported SQL type '{field.SqlType}' on column '{field.ColumnName}'.");
        }

        foreach (var join in definition.Joins)
        {
            if (!IsValidIdentifier(join.JoinTable) || !IsValidIdentifier(join.Alias) ||
                !IsValidIdentifier(join.LocalColumn) || !IsValidIdentifier(join.ForeignColumn))
            {
                return Fail("All Join table, alias, and key column names must be valid SQL identifiers.");
            }
            foreach (var (col, alias) in GetJoinOutputColumns(join))
            {
                if (!IsValidIdentifier(col) || !IsValidIdentifier(alias))
                    return Fail($"Invalid join select column or alias: {col}");
            }
        }

        foreach (var comp in definition.ComputedColumns)
        {
            if (!IsValidIdentifier(comp.ColumnName))
                return Fail($"Invalid calculated/combined column name: {comp.ColumnName}");
            if (!IsSafeSqlExpression(comp.SqlExpression))
                return Fail($"Invalid SQL expression on '{comp.ColumnName}'.");
        }

        var module = definition.ModuleName.Trim();
        var camelModule = char.ToLowerInvariant(module[0]) + module[1..];
        var pageTitle = string.IsNullOrWhiteSpace(definition.PageTitle) ? module : definition.PageTitle.Trim();
        var entityName = ToPascalCase(definition.TableName);

        var tableSql = await BuildCreateOrAlterTableSqlAsync(definition.TableName, pk, definition.Fields);
        var spSql = await BuildStoredProcedureSqlAsync(module, definition.TableName, pk, definition.Fields, definition.Joins, definition.ComputedColumns);
        var result = new PageGenerateResultDto
        {
            Success = true,
            Message = "Page code & SQL generated successfully.",
            SqlScript = tableSql
                + Environment.NewLine
                + BuildIndexingSql(definition.TableName, pk, definition.Fields, definition.Joins),
            StoredProcedureScript = spSql,
            EntityCode = BuildEntityCode(entityName, definition.Fields),
            ViewModelCode = BuildViewModelCode(module, definition.Fields, definition.Joins, definition.ComputedColumns),
            InterfaceCode = BuildInterfaceCode(module),
            ServiceCode = BuildServiceCode(module, entityName, definition.TableName.Trim(), pk, definition.Fields, definition.Joins, definition.ComputedColumns, definition.QueryMode, definition.StoredProcedureName),
            ControllerCode = BuildControllerCode(module, pageTitle),
            IndexViewCode = BuildIndexViewCode(module, pageTitle, definition.GridPosition),
            SetupViewCode = BuildSetupViewCode(module, definition.Fields),
            GridViewCode = BuildGridViewCode(module, pk, definition),
            JsCode = BuildJsCode(module, camelModule, pk, definition)
        };

        if (definition.ExecuteSqlOnDb)
        {
            if (!allowWriteAndSql)
                return Fail("Executing generated SQL from the UI is only permitted in Development environment.");

            var exists = await TableExistsAsync(definition.TableName.Trim());
            if (!exists || definition.AllowAlterExistingTable)
            {
                await ExecuteSqlBatchAsync(result.SqlScript);
            }
            else
            {
                var idxSql = BuildIndexingSql(definition.TableName.Trim(), pk, definition.Fields, definition.Joins);
                if (!string.IsNullOrWhiteSpace(idxSql))
                    await ExecuteSqlBatchAsync(idxSql);
            }
            await ExecuteSqlBatchAsync(result.StoredProcedureScript);
        }

        if (definition.CreateMenu)
        {
            await EnsureMenuEntryAsync(module, string.IsNullOrWhiteSpace(definition.MenuTitle) ? pageTitle : definition.MenuTitle,
                definition.MenuParentId ?? "0", definition.MenuIcon, definition.TableName);
        }

        if (definition.WriteFilesToProject)
        {
            if (!allowWriteAndSql)
                return Fail("Writing generated files to disk from the UI is only permitted in Development environment.");

            var solutionRoot = Path.GetFullPath(Path.Combine(contentRootPath, "..", ".."));
            var files = new Dictionary<string, string>
            {
                [$"Libraries/GCTL.Core/ViewModels/{module}/{module}SetupViewModel.cs"] = result.ViewModelCode,
                [$"Libraries/GCTL.Service/{module}/I{module}Service.cs"] = result.InterfaceCode,
                [$"Libraries/GCTL.Service/{module}/{module}Service.cs"] = result.ServiceCode,
                [$"UIs/GCTL.UI.Core/Controllers/{module}Controller.cs"] = result.ControllerCode,
                [$"UIs/GCTL.UI.Core/Views/{module}/Index.cshtml"] = result.IndexViewCode,
                [$"UIs/GCTL.UI.Core/Views/{module}/_Setup.cshtml"] = result.SetupViewCode,
                [$"UIs/GCTL.UI.Core/Views/{module}/_Grid.cshtml"] = result.GridViewCode,
                [$"UIs/GCTL.UI.Core/wwwroot/js/pages/{camelModule}.js"] = result.JsCode
            };

            foreach (var (relPath, content) in files)
            {
                var fullPath = Path.GetFullPath(Path.Combine(solutionRoot, relPath));
                if (!fullPath.StartsWith(solutionRoot, StringComparison.OrdinalIgnoreCase))
                    return Fail($"Invalid output path: {relPath}");

                Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                await File.WriteAllTextAsync(fullPath, content, Encoding.UTF8);
                result.WrittenFiles.Add(relPath);
            }

            await SaveDesignAsync(definition, contentRootPath);
        }

        return result;
    }

    private async Task<bool> TableExistsAsync(string tableName)
    {
        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();
            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(1) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName AND TABLE_TYPE = 'BASE TABLE'";
            cmd.Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 128) { Value = tableName });
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }
        return false;
    }

    private async Task ExecuteSqlBatchAsync(string sql)
    {
        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();
            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = sql;
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private async Task EnsureMenuEntryAsync(string module, string title, string parentId, string icon, string tableName)
    {
        var exists = await _context.CoreMenuTabs.AnyAsync(m => m.ControllerName == module && m.ViewName == "Index");
        if (exists) return;

        var maxOrder = await _context.CoreMenuTabs
            .Where(m => m.ParentId == parentId)
            .Select(m => (int?)m.OrderBy)
            .MaxAsync() ?? 0;

        var menuId = $"{(parentId == "0" ? "" : parentId)}{(maxOrder + 1):D2}";
        _context.CoreMenuTabs.Add(new CoreMenuTab
        {
            MenuId = menuId,
            Title = title,
            ParentId = string.IsNullOrWhiteSpace(parentId) ? "0" : parentId,
            OrderBy = maxOrder + 1,
            ControllerName = module,
            ViewName = "Index",
            Icon = string.IsNullOrWhiteSpace(icon) ? "fas fa-layer-group" : icon.Trim(),
            IsActive = true,
            TableName = tableName
        });
        await _context.SaveChangesAsync();
    }

    private static string BuildCreateTableSql(string tableName, string pk, List<PageFieldDto> fields)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"IF OBJECT_ID(N'[dbo].[{tableName}]', N'U') IS NULL");
        sb.AppendLine("BEGIN");
        sb.AppendLine($"    CREATE TABLE [dbo].[{tableName}] (");
        sb.AppendLine($"        [{pk}] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
        foreach (var f in fields)
        {
            var nullable = f.IsRequired ? "NOT NULL" : "NULL";
            sb.AppendLine($"        [{f.ColumnName}] {f.SqlType} {nullable},");
        }
        sb.AppendLine("        [LUser] NVARCHAR(50) NULL,");
        sb.AppendLine("        [LDate] DATETIME NULL,");
        sb.AppendLine("        [LIP] NVARCHAR(50) NULL,");
        sb.AppendLine("        [LMAC] NVARCHAR(50) NULL,");
        sb.AppendLine("        [ModifyDate] DATETIME NULL");
        sb.AppendLine("    );");
        sb.AppendLine("END");
        return sb.ToString();
    }

    private async Task<string> BuildCreateOrAlterTableSqlAsync(string tableName, string pk, List<PageFieldDto> fields)
    {
        var existingCols = new Dictionary<string, (string SqlType, bool IsNullable, bool IsIdentity)>(StringComparer.OrdinalIgnoreCase);
        bool tableExists = false;

        using (var conn = _dapperContext.CreateConnection())
        {
            if (conn is SqlConnection sqlConn)
            {
                await sqlConn.OpenAsync();
                using var existsCmd = sqlConn.CreateCommand();
                existsCmd.CommandText = "SELECT COUNT(1) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName AND TABLE_TYPE = 'BASE TABLE'";
                existsCmd.Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 128) { Value = tableName });
                tableExists = Convert.ToInt32(await existsCmd.ExecuteScalarAsync()) > 0;

                if (tableExists)
                {
                    using var colCmd = sqlConn.CreateCommand();
                    colCmd.CommandText = @"
                        SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, NUMERIC_PRECISION, NUMERIC_SCALE, IS_NULLABLE,
                               COLUMNPROPERTY(OBJECT_ID(@TableName), COLUMN_NAME, 'IsIdentity') AS IsIdentity
                        FROM INFORMATION_SCHEMA.COLUMNS
                        WHERE TABLE_NAME = @TableName";
                    colCmd.Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 128) { Value = tableName });
                    using var reader = await colCmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        var colName = reader.GetString(0);
                        var dt = reader.GetString(1).ToLowerInvariant();
                        var maxLen = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);
                        var prec = reader.IsDBNull(3) ? (byte?)null : reader.GetByte(3);
                        var scale = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4);
                        var isNull = string.Equals(reader.GetString(5), "YES", StringComparison.OrdinalIgnoreCase);
                        var isIdentity = !reader.IsDBNull(6) && reader.GetInt32(6) == 1;

                        var fullType = dt switch
                        {
                            "nvarchar" or "varchar" => maxLen == -1 ? $"{dt}(max)" : $"{dt}({maxLen})",
                            "decimal" or "numeric" => $"{dt}({prec ?? 18},{scale ?? 2})",
                            _ => dt
                        };
                        existingCols[colName] = (fullType, isNull, isIdentity);
                    }
                }
            }
        }

        if (!tableExists)
        {
            return BuildCreateTableSql(tableName, pk, fields);
        }

        var sb = new StringBuilder();
        sb.AppendLine($"-- ALTER TABLE [dbo].[{tableName}]");
        foreach (var f in fields)
        {
            if (string.Equals(f.ColumnName, pk, StringComparison.OrdinalIgnoreCase)) continue;
            var nullable = f.IsRequired ? "NOT NULL" : "NULL";

            if (!existingCols.TryGetValue(f.ColumnName, out var cur))
            {
                if (f.IsRequired)
                {
                    var defVal = f.SqlType.ToLowerInvariant() switch
                    {
                        "int" or "decimal(18,2)" or "bit" => "0",
                        "datetime" => "GETDATE()",
                        _ => "N''"
                    };
                    sb.AppendLine($"ALTER TABLE [dbo].[{tableName}] ADD [{f.ColumnName}] {f.SqlType} NOT NULL CONSTRAINT [DF_{tableName}_{f.ColumnName}] DEFAULT ({defVal});");
                }
                else
                {
                    sb.AppendLine($"ALTER TABLE [dbo].[{tableName}] ADD [{f.ColumnName}] {f.SqlType} NULL;");
                }
            }
            else if (!cur.IsIdentity && (!string.Equals(cur.SqlType, f.SqlType, StringComparison.OrdinalIgnoreCase) || cur.IsNullable == f.IsRequired))
            {
                sb.AppendLine($"ALTER TABLE [dbo].[{tableName}] ALTER COLUMN [{f.ColumnName}] {f.SqlType} {nullable};");
            }
        }

        var auditCols = new (string Name, string Type)[]
        {
            ("LUser", "NVARCHAR(50)"),
            ("LDate", "DATETIME"),
            ("LIP", "NVARCHAR(50)"),
            ("LMAC", "NVARCHAR(50)"),
            ("ModifyDate", "DATETIME")
        };
        foreach (var (name, type) in auditCols)
        {
            if (!existingCols.ContainsKey(name))
            {
                sb.AppendLine($"ALTER TABLE [dbo].[{tableName}] ADD [{name}] {type} NULL;");
            }
        }

        return sb.ToString();
    }

    private static string BuildIndexingSql(
        string tableName,
        string pk,
        List<PageFieldDto> fields,
        List<PageJoinDto> joins)
    {
        var sb = new StringBuilder();
        var emitted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AddIndex(string tbl, string col, string? includeCol = null)
        {
            if (!IsValidIdentifier(tbl) || !IsValidIdentifier(col)) return;
            if (string.Equals(tbl, tableName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(col, pk, StringComparison.OrdinalIgnoreCase))
                return;

            var ixName = $"IX_{tbl}_{col}";
            if (ixName.Length > 120) ixName = ixName[..120];
            if (!emitted.Add($"{tbl}.{col}")) return;

            var includeClause = (!string.IsNullOrWhiteSpace(includeCol) &&
                                 IsValidIdentifier(includeCol) &&
                                 !string.Equals(includeCol, col, StringComparison.OrdinalIgnoreCase))
                ? $" INCLUDE ([{includeCol}])"
                : string.Empty;

            sb.AppendLine($"IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = N'{tbl}' AND COLUMN_NAME = N'{col}')");
            sb.AppendLine($"   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'{ixName}' AND object_id = OBJECT_ID(N'[dbo].[{tbl}]'))");
            sb.AppendLine("BEGIN");
            sb.AppendLine($"    CREATE NONCLUSTERED INDEX [{ixName}] ON [dbo].[{tbl}] ([{col}] ASC){includeClause};");
            sb.AppendLine("END");
        }

        // Index Join columns on both local/source table and foreign table (with covering INCLUDE)
        foreach (var j in joins)
        {
            var srcTable = tableName;
            if (!string.IsNullOrWhiteSpace(j.SourceAlias) && !string.Equals(j.SourceAlias, "t", StringComparison.OrdinalIgnoreCase))
            {
                var parentJoin = joins.FirstOrDefault(x => string.Equals(x.Alias, j.SourceAlias, StringComparison.OrdinalIgnoreCase));
                if (parentJoin != null) srcTable = parentJoin.JoinTable;
            }
            AddIndex(srcTable, j.LocalColumn);
            AddIndex(j.JoinTable, j.ForeignColumn, j.SelectColumn);
        }

        // Index Searchable columns (skip nvarchar(max) which cannot be key-indexed)
        foreach (var f in fields.Where(x => x.IsSearchable))
        {
            if (f.SqlType.Equals("nvarchar(max)", StringComparison.OrdinalIgnoreCase)) continue;
            AddIndex(tableName, f.ColumnName);
        }

        return sb.ToString();
    }

    private async Task<string> BuildStoredProcedureSqlAsync(
        string module,
        string tableName,
        string pk,
        List<PageFieldDto> fields,
        List<PageJoinDto> joins,
        List<PageComputedColumnDto>? computedColumns = null)
    {
        var existingCols = (await GetTableColumnsAsync(tableName)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        bool tableExists = existingCols.Count > 0;
        bool hasLUser = !tableExists || existingCols.Contains("LUser");
        bool hasLDate = !tableExists || existingCols.Contains("LDate");

        var sb = new StringBuilder();
        sb.AppendLine($"CREATE OR ALTER PROCEDURE [dbo].[usp_{module}_GetPaginated]");
        sb.AppendLine("    @SearchTerm NVARCHAR(200) = NULL,");
        sb.AppendLine("    @PageNumber INT = 1,");
        sb.AppendLine("    @PageSize INT = 10,");
        sb.AppendLine($"    @SortColumn NVARCHAR(100) = N'{pk}',");
        sb.AppendLine("    @SortDirection NVARCHAR(4) = N'DESC'");
        sb.AppendLine("AS");
        sb.AppendLine("BEGIN");
        sb.AppendLine("    SET NOCOUNT ON;");
        sb.AppendLine("    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;");
        sb.AppendLine("    DECLARE @Page INT = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;");
        sb.AppendLine("    DECLARE @Take INT = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 ELSE @PageSize END;");
        sb.AppendLine("    DECLARE @Offset INT = (@Page - 1) * @Take;");
        sb.AppendLine("    DECLARE @Search NVARCHAR(202) = CASE WHEN @SearchTerm IS NULL OR LTRIM(RTRIM(@SearchTerm)) = N'' THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;");
        sb.AppendLine("    DECLARE @TotalRecords INT = 0;");
        sb.AppendLine();

        var searchable = fields.Where(f => f.IsSearchable).ToList();
        string whereClause = string.Empty;
        if (searchable.Count > 0)
        {
            var wSb = new StringBuilder();
            wSb.AppendLine("        WHERE (");
            for (var i = 0; i < searchable.Count; i++)
            {
                var orOp = i < searchable.Count - 1 ? " OR" : "";
                var colExpr = searchable[i].SqlType.StartsWith("nvarchar", StringComparison.OrdinalIgnoreCase)
                    ? $"src.[{searchable[i].ColumnName}]"
                    : $"CONVERT(NVARCHAR(50), src.[{searchable[i].ColumnName}])";
                wSb.AppendLine($"            {colExpr} LIKE @Search{orOp}");
            }
            wSb.Append("        )");
            whereClause = wSb.ToString();
        }

        sb.AppendLine("    IF @Search IS NULL");
        sb.AppendLine("    BEGIN");
        sb.AppendLine($"        SELECT @TotalRecords = ISNULL(SUM(p.rows), 0) FROM sys.partitions p WHERE p.object_id = OBJECT_ID(N'[dbo].[{tableName}]') AND p.index_id IN (0, 1);");
        sb.AppendLine("    END");
        if (searchable.Count > 0)
        {
            sb.AppendLine("    ELSE");
            sb.AppendLine("    BEGIN");
            sb.AppendLine($"        SELECT @TotalRecords = COUNT(1) FROM [dbo].[{tableName}] src WITH (NOLOCK)");
            sb.AppendLine(whereClause);
            sb.AppendLine("    END");
        }
        sb.AppendLine();
        sb.AppendLine("    ;WITH FilteredIds AS (");
        sb.AppendLine($"        SELECT src.[{pk}]");
        sb.AppendLine($"        FROM [dbo].[{tableName}] src WITH (NOLOCK)");
        if (searchable.Count > 0)
        {
            sb.AppendLine("        WHERE (@Search IS NULL OR (");
            for (var i = 0; i < searchable.Count; i++)
            {
                var orOp = i < searchable.Count - 1 ? " OR" : "";
                var colExpr = searchable[i].SqlType.StartsWith("nvarchar", StringComparison.OrdinalIgnoreCase)
                    ? $"src.[{searchable[i].ColumnName}]"
                    : $"CONVERT(NVARCHAR(50), src.[{searchable[i].ColumnName}])";
                sb.AppendLine($"            {colExpr} LIKE @Search{orOp}");
            }
            sb.AppendLine("        ))");
        }

        sb.AppendLine($"        ORDER BY src.[{pk}] DESC");
        sb.AppendLine("        OFFSET @Offset ROWS FETCH NEXT @Take ROWS ONLY");
        sb.AppendLine("    )");
        sb.AppendLine($"    SELECT CAST(t.[{pk}] AS NVARCHAR(100)) AS [PrimaryKeyValue], t.[{pk}],");
        foreach (var f in fields)
        {
            sb.AppendLine($"           t.[{f.ColumnName}],");
        }
        foreach (var j in joins)
        {
            foreach (var (col, alias) in GetJoinOutputColumns(j))
            {
                sb.AppendLine($"           {j.Alias}.[{col}] AS [{alias}],");
            }
        }
        if (computedColumns != null)
        {
            foreach (var c in computedColumns.Where(x => !string.IsNullOrWhiteSpace(x.ColumnName) && !string.IsNullOrWhiteSpace(x.SqlExpression)))
            {
                sb.AppendLine($"           ({c.SqlExpression}) AS [{c.ColumnName}],");
            }
        }
        if (hasLUser) sb.AppendLine("           t.[LUser],");
        if (hasLDate) sb.AppendLine("           t.[LDate],");
        sb.AppendLine("           @TotalRecords AS TotalRecords");
        sb.AppendLine("    FROM FilteredIds f");
        sb.AppendLine($"    INNER JOIN [dbo].[{tableName}] t WITH (NOLOCK) ON t.[{pk}] = f.[{pk}]");
        foreach (var j in joins)
        {
            var jt = j.JoinType?.ToUpperInvariant() switch
            {
                "INNER JOIN" => "INNER JOIN",
                "RIGHT JOIN" => "RIGHT JOIN",
                _ => "LEFT JOIN"
            };
            var srcAlias = IsValidIdentifier(j.SourceAlias) ? j.SourceAlias.Trim() : "t";
            sb.AppendLine($"    {jt} [dbo].[{j.JoinTable}] {j.Alias} WITH (NOLOCK) ON {srcAlias}.[{j.LocalColumn}] = {j.Alias}.[{j.ForeignColumn}]");
        }
        sb.AppendLine($"    ORDER BY t.[{pk}] DESC");
        sb.AppendLine("    OPTION (RECOMPILE);");
        sb.AppendLine("END");
        return sb.ToString();
    }

    private static string BuildEntityCode(string entityName, List<PageFieldDto> fields)
    {
        var sb = new StringBuilder();
        sb.AppendLine("namespace GCTL.Data.Models;");
        sb.AppendLine();
        sb.AppendLine($"public partial class {entityName}");
        sb.AppendLine("{");
        sb.AppendLine("    public int AutoId { get; set; }");
        foreach (var f in fields)
        {
            sb.AppendLine($"    public {MapCSharpType(f.SqlType, f.IsRequired)} {f.ColumnName} {{ get; set; }}");
        }
        sb.AppendLine("    public string? Luser { get; set; }");
        sb.AppendLine("    public DateTime? Ldate { get; set; }");
        sb.AppendLine("    public string? Lip { get; set; }");
        sb.AppendLine("    public string? Lmac { get; set; }");
        sb.AppendLine("    public DateTime? ModifyDate { get; set; }");
        sb.AppendLine("}");
        return sb.ToString();
    }

    private static string BuildViewModelCode(string module, List<PageFieldDto> fields, List<PageJoinDto> joins, List<PageComputedColumnDto>? computedColumns = null)
    {
        var sb = new StringBuilder();
        sb.AppendLine("namespace GCTL.Core.ViewModels." + module + ";");
        sb.AppendLine();
        sb.AppendLine($"public class {module}SetupViewModel : BaseViewModel");
        sb.AppendLine("{");
        sb.AppendLine("    public string? PrimaryKeyValue { get; set; }");
        foreach (var f in fields)
        {
            sb.AppendLine($"    public {MapCSharpType(f.SqlType, f.IsRequired)} {f.ColumnName} {{ get; set; }}");
        }
        foreach (var j in joins)
        {
            foreach (var (_, alias) in GetJoinOutputColumns(j))
            {
                sb.AppendLine($"    public string? {alias} {{ get; set; }}");
            }
        }
        if (computedColumns != null)
        {
            foreach (var c in computedColumns.Where(x => !string.IsNullOrWhiteSpace(x.ColumnName)))
            {
                sb.AppendLine($"    public {MapCSharpType(c.DataType, false)} {c.ColumnName} {{ get; set; }}");
            }
        }
        sb.AppendLine("    public int TotalRecords { get; set; }");
        sb.AppendLine("}");
        return sb.ToString();
    }

    private static string BuildInterfaceCode(string module)
    {
        return $@"using GCTL.Core.ViewModels.{module};

namespace GCTL.Service.{module};

public interface I{module}Service
{{
    Task<(List<{module}SetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(string? search, int page, int pageSize, string? sortColumn, string? sortDirection);
    Task<{module}SetupViewModel?> GetByIdAsync(string id);
    Task<(bool Success, string Message)> SaveAsync({module}SetupViewModel model);
    Task<(bool Success, string Message)> DeleteAsync(List<string> ids, string? deletedBy, string? ip, string? mac);
}}
";
    }

    private static string BuildServiceCode(
        string module,
        string entityName,
        string tableName,
        string pk,
        List<PageFieldDto> fields,
        List<PageJoinDto> joins,
        List<PageComputedColumnDto> computedColumns,
        string queryMode,
        string? customSpName)
    {
        var fieldColsCsv = string.Join(",", fields.Select(f => $"'{f.ColumnName}'"));
        var dapperCrudMethods = $@"    public async Task<{module}SetupViewModel?> GetByIdAsync(string id)
    {{
        if (string.IsNullOrWhiteSpace(id)) return null;
        using var conn = _dapperContext.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<{module}SetupViewModel>(
            ""SELECT TOP 1 CAST([{pk}] AS NVARCHAR(100)) AS PrimaryKeyValue, * FROM [dbo].[{tableName}] WITH (NOLOCK) WHERE CAST([{pk}] AS NVARCHAR(100)) = @Id"",
            new {{ Id = id.Trim() }});
    }}

    public async Task<(bool Success, string Message)> SaveAsync({module}SetupViewModel model)
    {{
        try
        {{
            using var conn = _dapperContext.CreateConnection();
            if (conn is SqlConnection sqlConn) await sqlConn.OpenAsync();

            var key = model.PrimaryKeyValue?.Trim();
            var exists = !string.IsNullOrEmpty(key) && await conn.ExecuteScalarAsync<int>(
                ""SELECT COUNT(1) FROM [dbo].[{tableName}] WHERE CAST([{pk}] AS NVARCHAR(100)) = @Id"",
                new {{ Id = key }}) > 0;

            var colMeta = (await conn.QueryAsync<(string ColName, int IsIdentity)>(
                ""SELECT COLUMN_NAME, ISNULL(COLUMNPROPERTY(OBJECT_ID(@Tbl), COLUMN_NAME, 'IsIdentity'), 0) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @Tbl"",
                new {{ Tbl = ""{tableName}"" }})).ToList();

            var allTableCols = colMeta.Select(x => x.ColName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var identityCols = colMeta.Where(x => x.IsIdentity == 1).Select(x => x.ColName).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var pkIsIdentity = identityCols.Contains(""{pk}"");
            var editableCols = new[] {{ {fieldColsCsv} }}.Where(c => !identityCols.Contains(c) && allTableCols.Contains(c)).ToList();

            if (exists)
            {{
                if (editableCols.Count == 0) return (true, ""Updated successfully."");
                var setParts = editableCols.Select(c => $""[{{c}}] = @{{c}}"").ToList();
                if (allTableCols.Contains(""ModifyDate"")) setParts.Add(""[ModifyDate] = GETDATE()"");
                if (allTableCols.Contains(""UpdatedAt"")) setParts.Add(""[UpdatedAt] = GETDATE()"");
                var setClause = string.Join("", "", setParts);
                await conn.ExecuteAsync(
                    $""UPDATE [dbo].[{tableName}] SET {{setClause}} WHERE CAST([{pk}] AS NVARCHAR(100)) = @PrimaryKeyValue"",
                    model);
                return (true, ""Updated successfully."");
            }}

            var p = new DynamicParameters(model);
            var insertCols = new List<string>();
            var insertVals = new List<string>();
            if (!pkIsIdentity)
            {{
                var maxCode = await conn.ExecuteScalarAsync<int?>(
                    ""SELECT MAX(TRY_CAST([{pk}] AS INT)) FROM [dbo].[{tableName}]"") ?? 0;
                var nextCode = (maxCode + 1).ToString(""D2"");
                p.Add(""GeneratedPk"", nextCode);
                insertCols.Add(""[{pk}]"");
                insertVals.Add(""@GeneratedPk"");
            }}
            foreach (var c in editableCols)
            {{
                insertCols.Add($""[{{c}}]"");
                insertVals.Add($""@{{c}}"");
            }}
            if (allTableCols.Contains(""LDate"")) {{ insertCols.Add(""[LDate]""); insertVals.Add(""GETDATE()""); }}
            if (allTableCols.Contains(""CreatedAt"")) {{ insertCols.Add(""[CreatedAt]""); insertVals.Add(""GETDATE()""); }}

            await conn.ExecuteAsync(
                $""INSERT INTO [dbo].[{tableName}] ({{string.Join("", "", insertCols)}}) VALUES ({{string.Join("", "", insertVals)}})"",
                p);
            return (true, ""Saved successfully."");
        }}
        catch (Exception ex)
        {{
            return (false, ex.Message);
        }}
    }}

    public async Task<(bool Success, string Message)> DeleteAsync(List<string> ids, string? deletedBy, string? ip, string? mac)
    {{
        if (ids == null || ids.Count == 0) return (false, ""No items selected."");
        using var conn = _dapperContext.CreateConnection();
        await conn.ExecuteAsync(""DELETE FROM [dbo].[{tableName}] WHERE CAST([{pk}] AS NVARCHAR(100)) IN @Ids"", new {{ Ids = ids }});
        return (true, ""Deleted successfully."");
    }}";
        if (string.Equals(queryMode, "LINQ", StringComparison.OrdinalIgnoreCase))
        {
            var joinLines = new StringBuilder();
            var selectLines = new StringBuilder();
            selectLines.AppendLine($"            PrimaryKeyValue = t.{pk}.ToString(),");
            foreach (var f in fields)
            {
                selectLines.AppendLine($"            {f.ColumnName} = t.{f.ColumnName},");
            }

            for (int i = 0; i < joins.Count; i++)
            {
                var j = joins[i];
                var jEntity = ToPascalCase(j.JoinTable);
                var alias = string.IsNullOrWhiteSpace(j.Alias) ? $"j{i + 1}" : j.Alias;
                var outCols = GetJoinOutputColumns(j).ToList();
                if (string.Equals(j.JoinType, "INNER JOIN", StringComparison.OrdinalIgnoreCase))
                {
                    joinLines.AppendLine($"            join {alias} in _context.Set<{jEntity}>().AsNoTracking() on t.{j.LocalColumn} equals {alias}.{j.ForeignColumn}");
                    foreach (var (col, outAlias) in outCols)
                        selectLines.AppendLine($"            {outAlias} = {alias}.{col},");
                }
                else
                {
                    joinLines.AppendLine($"            join {alias}Tmp in _context.Set<{jEntity}>().AsNoTracking() on t.{j.LocalColumn} equals {alias}Tmp.{j.ForeignColumn} into {alias}Grp");
                    joinLines.AppendLine($"            from {alias} in {alias}Grp.DefaultIfEmpty()");
                    foreach (var (col, outAlias) in outCols)
                        selectLines.AppendLine($"            {outAlias} = {alias} != null ? {alias}.{col} : null,");
                }
            }
            foreach (var c in computedColumns.Where(x => !string.IsNullOrWhiteSpace(x.ColumnName)))
            {
                var linqExpr = !string.IsNullOrWhiteSpace(c.LinqExpression) ? c.LinqExpression : "null /* TODO: LINQ expression */";
                selectLines.AppendLine($"            {c.ColumnName} = {linqExpr},");
            }

            var firstText = fields.FirstOrDefault(f => f.IsSearchable && f.SqlType.StartsWith("nvarchar", StringComparison.OrdinalIgnoreCase));
            var searchBlock = firstText != null
                ? $@"        if (!string.IsNullOrWhiteSpace(search))
        {{
            var s = search.Trim();
            query = query.Where(x => x.{firstText.ColumnName} != null && x.{firstText.ColumnName}.Contains(s));
        }}"
                : "        // Add custom LINQ search filters as needed";

            return $@"using GCTL.Core.ViewModels.{module};
using GCTL.Data.Context;
using GCTL.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GCTL.Service.{module};

public class {module}Service : I{module}Service
{{
    private readonly GctlHrmContext _context;

    public {module}Service(GctlHrmContext context)
    {{
        _context = context;
    }}

    public async Task<(List<{module}SetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(
        string? search, int page, int pageSize, string? sortColumn, string? sortDirection)
    {{
        var query =
            from t in _context.Set<{entityName}>().AsNoTracking()
{joinLines}            select new {module}SetupViewModel
            {{
{selectLines.ToString().TrimEnd()}
            }};

{searchBlock}

        var total = await query.CountAsync();
        var data = await query
            .OrderByDescending(x => x.PrimaryKeyValue)
            .Skip((Math.Max(1, page) - 1) * Math.Max(1, pageSize))
            .Take(Math.Max(1, pageSize))
            .ToListAsync();

        return (data, total);
    }}

    {dapperCrudMethods}
}}
";
        }

        var spName = string.IsNullOrWhiteSpace(customSpName) ? $"usp_{module}_GetPaginated" : customSpName.Trim();
        return $@"using System.Data;
using Dapper;
using GCTL.Core.ViewModels.{module};
using GCTL.Data.DapperContext;
using Microsoft.Data.SqlClient;

namespace GCTL.Service.{module};

public class {module}Service : I{module}Service
{{
    private readonly DapperContext _dapperContext;

    public {module}Service(DapperContext dapperContext)
    {{
        _dapperContext = dapperContext;
    }}

    public async Task<(List<{module}SetupViewModel> Data, int TotalRecords)> GetPaginatedAsync(
        string? search, int page, int pageSize, string? sortColumn, string? sortDirection)
    {{
        using var conn = _dapperContext.CreateConnection();
        var rows = (await conn.QueryAsync<{module}SetupViewModel>(
            ""{spName}"",
            new {{ SearchTerm = search, PageNumber = page, PageSize = pageSize, SortColumn = sortColumn ?? ""{pk}"", SortDirection = sortDirection ?? ""DESC"" }},
            commandType: CommandType.StoredProcedure)).ToList();

        var total = rows.FirstOrDefault()?.TotalRecords ?? rows.Count;
        return (rows, total);
    }}

{dapperCrudMethods}
}}
";
    }

    private static string BuildControllerCode(string module, string pageTitle)
    {
        return $@"using GCTL.Core.ViewModels.{module};
using GCTL.Service.{module};
using GCTL.UI.Core.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.UI.Core.Controllers;

[Authorize]
public class {module}Controller : BaseController
{{
    private readonly I{module}Service _service;

    public {module}Controller(I{module}Service service)
    {{
        _service = service;
    }}

    [ModulePermission(PermissionType.Page)]
    public IActionResult Index()
    {{
        ViewData[""Title""] = ""{pageTitle}"";
        return View(new {module}SetupViewModel());
    }}

    [HttpGet]
    public async Task<IActionResult> GetPaginatedData(int draw = 1, int start = 0, int length = 10)
    {{
        var page = (start / Math.Max(1, length)) + 1;
        var search = Request.Query[""search[value]""].FirstOrDefault();
        var (data, total) = await _service.GetPaginatedAsync(search, page, length, null, ""DESC"");
        return Json(new {{ draw, recordsTotal = total, recordsFiltered = total, data }});
    }}

    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {{
        var item = await _service.GetByIdAsync(id);
        return Json(item);
    }}

    [HttpPost]
    [ModulePermission(PermissionType.Add)]
    public async Task<IActionResult> Save({module}SetupViewModel model)
    {{
        var (success, message) = await _service.SaveAsync(model);
        return Json(new {{ isSuccess = success, message }});
    }}

    [HttpPost]
    [ModulePermission(PermissionType.Delete)]
    public async Task<IActionResult> Delete([FromBody] List<string> ids)
    {{
        var (success, message) = await _service.DeleteAsync(ids, LoginInfo?.Username, LoginInfo?.IPAddress, LoginInfo?.MacAddress);
        return Json(new {{ isSuccess = success, message }});
    }}
}}
";
    }

    private static string BuildIndexViewCode(string module, string pageTitle, string gridPosition)
    {
        var camel = char.ToLowerInvariant(module[0]) + module[1..];
        var isBottom = string.Equals(gridPosition, "Bottom", StringComparison.OrdinalIgnoreCase);
        var setupCol = isBottom ? "col-12" : "col-lg-5";
        var gridCol = isBottom ? "col-12" : "col-lg-7";
        return $@"@model GCTL.Core.ViewModels.{module}.{module}SetupViewModel
@{{
    ViewData[""Title""] = ""{pageTitle}"";
}}

<div class=""container-fluid py-2"">
    @await Html.PartialAsync(""_Toolbars"", new GCTL.UI.Core.ViewModels.ToobarModel
    {{
        Title = ""{pageTitle}"",
        ShowSave = true, ShowClear = true, ShowDelete = true,
        SaveBtnClass = ""js-{camel}-save"",
        ClearBtnClass = ""js-{camel}-clear"",
        DeleteBtnClass = ""js-{camel}-delete""
    }})
    <div class=""row g-3"">
        <div class=""{setupCol}"">
            @await Html.PartialAsync(""_Setup"", Model)
        </div>
        <div class=""{gridCol}"">
            @await Html.PartialAsync(""_Grid"")
        </div>
    </div>
    <partial name=""_BottomNavigation"" />
</div>

@section Scripts {{
    <script src=""~/js/pages/{camel}.js"" asp-append-version=""true""></script>
}}
";
    }

    private static string BuildSetupViewCode(string module, List<PageFieldDto> fields)
    {
        var camel = char.ToLowerInvariant(module[0]) + module[1..];
        var sb = new StringBuilder();
        sb.AppendLine($"@model GCTL.Core.ViewModels.{module}.{module}SetupViewModel");
        sb.AppendLine($"<form id=\"{camel}-form\" class=\"card p-3\">");
        sb.AppendLine("    @Html.AntiForgeryToken()");
        sb.AppendLine("    <input type=\"hidden\" asp-for=\"PrimaryKeyValue\" />");
        sb.AppendLine("    <div class=\"row g-2\">");
        foreach (var f in fields)
        {
            if (f.IsHidden)
            {
                sb.AppendLine($"    <input type=\"hidden\" asp-for=\"{f.ColumnName}\" />");
                continue;
            }

            var colWidth = Math.Clamp(f.ColWidth <= 0 ? 6 : f.ColWidth, 1, 12);
            var heightPx = Math.Clamp(f.HeightPx <= 0 ? 36 : f.HeightPx, 28, 300);
            var roAttr = f.IsReadOnly ? " readonly=\"readonly\"" : "";
            var disAttr = f.IsReadOnly ? " disabled=\"disabled\"" : "";
            sb.AppendLine($"    <div class=\"col-md-{colWidth} mb-2\">");
            sb.AppendLine($"        <div class=\"d-flex justify-content-between align-items-center\">");
            sb.AppendLine($"            <label asp-for=\"{f.ColumnName}\" class=\"form-label small fw-semibold\">{f.Label}</label>");
            if (f.ShowQuickAddPlus || !string.IsNullOrWhiteSpace(f.QuickAddUrl))
            {
                var qUrl = string.IsNullOrWhiteSpace(f.QuickAddUrl) ? "#" : f.QuickAddUrl;
                sb.AppendLine($"            <button type=\"button\" class=\"btn btn-link btn-sm p-0 js-quick-add\" data-url=\"{qUrl}\" data-target=\"#{f.ColumnName}\" data-title=\"Add {f.Label}\" title=\"Add {f.Label}\"><i class=\"fas fa-plus-circle text-primary\"></i></button>");
            }
            sb.AppendLine("        </div>");

            if (f.InputType == "SingleDropdown" || f.InputType == "MultiDropdown")
            {
                var cls = f.InputType == "MultiDropdown" ? "custom-select-multi" : "custom-select-single";
                var mult = f.InputType == "MultiDropdown" ? " multiple=\"multiple\"" : "";
                var ajax = !string.IsNullOrWhiteSpace(f.LookupUrl) ? $" data-ajax-url=\"{f.LookupUrl}\" data-page-size=\"10\"" : "";
                sb.AppendLine($"        <select asp-for=\"{f.ColumnName}\" class=\"form-select form-select-sm {cls}\"{mult}{ajax}{disAttr} data-placeholder=\"Select {f.Label}\" style=\"height: {heightPx}px;\"></select>");
            }
            else if (f.InputType == "Date")
            {
                sb.AppendLine($"        <input asp-for=\"{f.ColumnName}\" class=\"form-control form-control-sm custom-datepicker\" placeholder=\"Select Date\"{roAttr} style=\"height: {heightPx}px;\" />");
            }
            else if (f.InputType == "Checkbox")
            {
                sb.AppendLine($"        <div class=\"form-check pt-1\"><input asp-for=\"{f.ColumnName}\" class=\"form-check-input\" type=\"checkbox\"{disAttr} /></div>");
            }
            else if (f.InputType == "TextArea")
            {
                sb.AppendLine($"        <textarea asp-for=\"{f.ColumnName}\" class=\"form-control form-control-sm\"{roAttr} style=\"height: {heightPx}px;\"></textarea>");
            }
            else
            {
                sb.AppendLine($"        <input asp-for=\"{f.ColumnName}\" class=\"form-control form-control-sm\"{roAttr} style=\"height: {heightPx}px;\" />");
            }
            sb.AppendLine("    </div>");
        }
        sb.AppendLine("    </div>");
        sb.AppendLine("    <partial name=\"_Auditing\" model=\"Model\" />");
        sb.AppendLine($"    @await Html.PartialAsync(\"_Toolbars\", new GCTL.UI.Core.ViewModels.ToobarModel {{ IsPlain = true, ShowSave = true, ShowClear = true, SaveBtnClass = \"js-{camel}-save\", ClearBtnClass = \"js-{camel}-clear\" }})");
        sb.AppendLine("</form>");
        return sb.ToString();
    }

    private static string MapAlignClass(string? align) => align?.ToLowerInvariant() switch
    {
        "center" => "text-center",
        "right" => "text-end",
        _ => "text-start"
    };

    private static string BuildGridViewCode(string module, string pk, PageDefinitionDto def)
    {
        var camel = char.ToLowerInvariant(module[0]) + module[1..];
        var pkProp = char.ToLowerInvariant(pk[0]) + pk[1..];
        var bgCss = string.Equals(def.GridHeaderBgType, "Gradient", StringComparison.OrdinalIgnoreCase)
            ? $"linear-gradient(135deg, {def.GridHeaderBgColor}, {def.GridHeaderGradientEnd})"
            : def.GridHeaderBgColor;
        var fw = def.GridHeaderBold ? "bold" : "normal";
        var fs = def.GridHeaderItalic ? "italic" : "normal";

        var sb = new StringBuilder();
        sb.AppendLine("@using GCTL.UI.Core.ViewModels");
        sb.AppendLine($"<style>#{camel}-grid thead th {{ background: {bgCss} !important; color: {def.GridHeaderTextColor} !important; font-weight: {fw}; font-style: {fs}; }}</style>");
        sb.AppendLine("@await Html.PartialAsync(\"_CustomGrid\", new GridModel");
        sb.AppendLine("{");
        sb.AppendLine($"    GridId = \"{camel}-grid\",");
        sb.AppendLine($"    AjaxUrl = \"/{module}/GetPaginatedData\",");
        sb.AppendLine("    ServerSide = true,");
        sb.AppendLine("    ShowCheckbox = true,");
        sb.AppendLine($"    CheckboxClass = \"{camel}-checkbox\",");
        sb.AppendLine($"    CheckAllId = \"{camel}-check-all\",");
        sb.AppendLine("    CheckColumnData = \"primaryKeyValue\",");
        sb.AppendLine("    Columns = new()");
        sb.AppendLine("    {");
        sb.AppendLine($"        new() {{ Data = \"{pkProp}\", Header = \"{pk}\", Align = \"{def.PkBodyAlign}\", IsEditLink = {(def.PkIsEditLink ? "true" : "false")}, EditSelectorClass = \"js-{camel}-edit\" }},");
        foreach (var f in def.Fields.Where(x => x.ShowInGrid))
        {
            var prop = char.ToLowerInvariant(f.ColumnName[0]) + f.ColumnName[1..];
            var isLink = f.IsEditLink ? "true" : "false";
            sb.AppendLine($"        new() {{ Data = \"{prop}\", Header = \"{f.Label}\", Align = \"{f.GridBodyAlign}\", IsEditLink = {isLink}, EditSelectorClass = \"js-{camel}-edit\" }},");
        }
        foreach (var j in def.Joins.Where(x => x.ShowInGrid))
        {
            foreach (var (_, alias) in GetJoinOutputColumns(j))
            {
                var prop = char.ToLowerInvariant(alias[0]) + alias[1..];
                sb.AppendLine($"        new() {{ Data = \"{prop}\", Header = \"{alias}\", Align = \"{def.GridBodyAlign}\" }},");
            }
        }
        foreach (var c in def.ComputedColumns.Where(x => x.ShowInGrid && !string.IsNullOrWhiteSpace(x.ColumnName)))
        {
            var prop = char.ToLowerInvariant(c.ColumnName[0]) + c.ColumnName[1..];
            var hdr = string.IsNullOrWhiteSpace(c.Label) ? c.ColumnName : c.Label;
            sb.AppendLine($"        new() {{ Data = \"{prop}\", Header = \"{hdr}\", Align = \"{c.GridBodyAlign}\" }},");
        }
        sb.AppendLine("    }");
        sb.AppendLine("})");
        return sb.ToString();
    }

    private static string BuildJsCode(string module, string camel, string pk, PageDefinitionDto def)
    {
        var pkProp = char.ToLowerInvariant(pk[0]) + pk[1..];
        var populateLines = new StringBuilder();
        foreach (var f in def.Fields)
        {
            var prop = char.ToLowerInvariant(f.ColumnName[0]) + f.ColumnName[1..];
            if (f.InputType == "Checkbox")
                populateLines.AppendLine($"                $('#{f.ColumnName}').prop('checked', !!item.{prop});");
            else if (f.InputType == "SingleDropdown" || f.InputType == "MultiDropdown")
                populateLines.AppendLine($"                $('#{f.ColumnName}').val(item.{prop}).trigger('change');");
            else
                populateLines.AppendLine($"                $('#{f.ColumnName}').val(item.{prop} ?? '');");
        }

        return $@"$(function () {{
    if ($.gctlGrid && typeof $.gctlGrid.initFromModel === 'function') {{
        $.gctlGrid.initFromModel({{ gridId: '{camel}-grid' }});
    }}

    function reloadGrid() {{
        var dt = ($.gctlGrid && typeof $.gctlGrid.getTable === 'function') ? $.gctlGrid.getTable('{camel}-grid') : null;
        if (dt) dt.ajax.reload(null, false);
    }}

    $(document).on('click', '.js-{camel}-edit', function () {{
        var id = $(this).data('id');
        if (!id) return;
        $.get('/{module}/GetById', {{ id: id }}, function (item) {{
            if (!item) return;
            $('#PrimaryKeyValue').val(item.primaryKeyValue ?? item.{pkProp} ?? id);
{populateLines.ToString().TrimEnd()}
        }});
    }});

    $(document).on('click', '.js-{camel}-save', function () {{
        $.post('/{module}/Save', $('#{camel}-form').serialize(), function (res) {{
            if (res.isSuccess) {{
                toastr.success(res.message);
                $('#{camel}-form')[0].reset();
                $('#PrimaryKeyValue').val('');
                reloadGrid();
            }} else {{
                toastr.error(res.message);
            }}
        }});
    }});

    $(document).on('click', '.js-{camel}-clear', function () {{
        $('#{camel}-form')[0].reset();
        $('#PrimaryKeyValue').val('');
    }});

    $(document).on('click', '.js-{camel}-delete', function () {{
        var ids = [];
        $('.{camel}-checkbox:checked').each(function () {{
            var v = $(this).val();
            if (v) ids.push(String(v));
        }});
        if (ids.length === 0) {{
            toastr.warning('Please select at least one record to delete.');
            return;
        }}
        var token = $('input[name=""__RequestVerificationToken""]').val();
        $.ajax({{
            url: '/{module}/Delete',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? {{ 'RequestVerificationToken': token }} : {{}},
            data: JSON.stringify(ids),
            success: function (res) {{
                if (res.isSuccess) {{
                    toastr.success(res.message);
                    reloadGrid();
                }} else {{
                    toastr.error(res.message);
                }}
            }}
        }});
    }});
}});
";
    }

    private static bool IsValidIdentifier(string? value)
        => !string.IsNullOrWhiteSpace(value) && SafeIdentifier.IsMatch(value.Trim());

    private static string joinTableOrEmpty(string? s) => s?.Trim() ?? string.Empty;

    private static bool IsSafeSqlExpression(string? expr)
    {
        if (string.IsNullOrWhiteSpace(expr)) return false;
        if (expr.Contains(';') || expr.Contains("--") || expr.Contains("/*")) return false;
        return !Regex.IsMatch(expr, @"\b(DROP|DELETE|UPDATE|INSERT|ALTER|CREATE|EXEC|EXECUTE|TRUNCATE|MERGE)\b", RegexOptions.IgnoreCase);
    }

    private static IEnumerable<(string ColName, string Alias)> GetJoinOutputColumns(PageJoinDto j)
    {
        var cols = j.SelectColumns?.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (cols != null && cols.Count > 0)
        {
            if (cols.Count == 1 && !string.IsNullOrWhiteSpace(j.SelectAlias))
            {
                yield return (cols[0].Trim(), j.SelectAlias.Trim());
            }
            else
            {
                foreach (var c in cols)
                {
                    var alias = (string.Equals(c, j.SelectColumn, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(j.SelectAlias))
                        ? j.SelectAlias.Trim()
                        : c.Trim();
                    yield return (c.Trim(), alias);
                }
            }
            yield break;
        }

        if (!string.IsNullOrWhiteSpace(j.SelectColumn))
        {
            var alias = string.IsNullOrWhiteSpace(j.SelectAlias) ? j.SelectColumn.Trim() : j.SelectAlias.Trim();
            yield return (j.SelectColumn.Trim(), alias);
        }
    }

    private static string MapCSharpType(string sqlType, bool isRequired)
    {
        var lower = sqlType.ToLowerInvariant();
        var suffix = isRequired ? "" : "?";
        if (lower == "int") return "int" + suffix;
        if (lower.StartsWith("decimal")) return "decimal" + suffix;
        if (lower == "bit") return "bool" + suffix;
        if (lower == "datetime") return "DateTime" + suffix;
        return "string?";
    }

    private static string ToPascalCase(string name)
    {
        var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(parts.Select(p => char.ToUpperInvariant(p[0]) + p[1..].ToLowerInvariant()));
    }

    private static PageGenerateResultDto Fail(string message)
        => new() { Success = false, Message = message };

    public async Task<List<SpInfoDto>> GetStoredProceduresAsync()
    {
        var list = new List<SpInfoDto>();
        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();
            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = @"
                SELECT s.name AS SchemaName, p.name AS ProcedureName
                FROM sys.procedures p
                INNER JOIN sys.schemas s ON p.schema_id = s.schema_id
                WHERE p.is_ms_shipped = 0
                ORDER BY s.name, p.name";
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new SpInfoDto
                {
                    SchemaName = reader.GetString(0),
                    ProcedureName = reader.GetString(1)
                });
            }
        }
        return list;
    }

    public async Task<List<SpParameterDto>> GetStoredProcedureParametersAsync(string spName)
    {
        var list = new List<SpParameterDto>();
        if (string.IsNullOrWhiteSpace(spName)) return list;

        var cleanName = spName.Contains('.') ? spName[(spName.IndexOf('.') + 1)..] : spName;
        if (!IsValidIdentifier(cleanName)) return list;

        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();
            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = @"
                SELECT par.name, t.name AS DataType, par.is_output
                FROM sys.parameters par
                INNER JOIN sys.types t ON par.user_type_id = t.user_type_id
                INNER JOIN sys.procedures p ON par.object_id = p.object_id
                WHERE p.name = @SpName
                ORDER BY par.parameter_id";
            cmd.Parameters.Add(new SqlParameter("@SpName", SqlDbType.NVarChar, 128) { Value = cleanName });
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new SpParameterDto
                {
                    Name = reader.GetString(0),
                    DataType = reader.GetString(1),
                    IsOutput = reader.GetBoolean(2)
                });
            }
        }
        return list;
    }

    public async Task<SpExecuteResultDto> ExecuteStoredProcedureAsync(SpExecuteRequestDto request)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        if (request == null || string.IsNullOrWhiteSpace(request.ProcedureName))
        {
            return new SpExecuteResultDto { Success = false, Message = "Stored Procedure name is required." };
        }

        var parts = request.ProcedureName.Trim().Split('.');
        if (parts.Length > 2 || parts.Any(p => !IsValidIdentifier(p.Trim('[', ']'))))
        {
            return new SpExecuteResultDto { Success = false, Message = "Invalid Stored Procedure name." };
        }

        var safeSpName = string.Join(".", parts.Select(p => $"[{p.Trim('[', ']')}]"));
        var res = new SpExecuteResultDto();

        try
        {
            using var conn = _dapperContext.CreateConnection();
            if (conn is SqlConnection sqlConn)
            {
                await sqlConn.OpenAsync();
                using var cmd = sqlConn.CreateCommand();
                cmd.CommandText = safeSpName;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;

                foreach (var p in request.Parameters)
                {
                    if (string.IsNullOrWhiteSpace(p.Name)) continue;
                    var paramName = p.Name.StartsWith("@") ? p.Name : "@" + p.Name;
                    object val = string.IsNullOrWhiteSpace(p.Value) ? DBNull.Value : p.Value;
                    cmd.Parameters.AddWithValue(paramName, val);
                }

                using var reader = await cmd.ExecuteReaderAsync();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    res.Columns.Add(reader.GetName(i));
                }

                int rowCount = 0;
                while (await reader.ReadAsync() && rowCount < 500)
                {
                    var row = new Dictionary<string, object?>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var val = reader.IsDBNull(i) ? null : reader.GetValue(i);
                        row[res.Columns[i]] = val;
                    }
                    res.Rows.Add(row);
                    rowCount++;
                }

                sw.Stop();
                res.Success = true;
                res.ElapsedMs = sw.ElapsedMilliseconds;
                res.Message = $"Executed {safeSpName} in {res.ElapsedMs} ms ({res.Rows.Count} rows returned).";
                return res;
            }

            return new SpExecuteResultDto { Success = false, Message = "SQL Connection unavailable." };
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new SpExecuteResultDto
            {
                Success = false,
                ElapsedMs = sw.ElapsedMilliseconds,
                Message = ex.Message
            };
        }
    }

    public async Task<PageDefinitionDto?> GetSavedDesignAsync(string tableName, string contentRootPath)
    {
        if (!IsValidIdentifier(tableName)) return null;
        var path = Path.Combine(contentRootPath, "App_Data", "PageDesigns", $"{tableName}.json");
        if (!File.Exists(path)) return null;

        var json = await File.ReadAllTextAsync(path, Encoding.UTF8);
        var dto = JsonSerializer.Deserialize<PageDefinitionDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (dto != null) dto.HasSavedDesign = true;
        return dto;
    }

    public async Task SaveDesignAsync(PageDefinitionDto definition, string contentRootPath)
    {
        if (!IsValidIdentifier(definition.TableName)) return;
        var dir = Path.Combine(contentRootPath, "App_Data", "PageDesigns");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{definition.TableName.Trim()}.json");
        var json = JsonSerializer.Serialize(definition, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(path, json, Encoding.UTF8);
    }

    public async Task<string> GetStoredProcedureDefinitionAsync(string spName)
    {
        if (string.IsNullOrWhiteSpace(spName)) return string.Empty;
        var parts = spName.Trim().Split('.');
        if (parts.Length > 2 || parts.Any(p => !IsValidIdentifier(p.Trim('[', ']')))) return string.Empty;
        var clean = string.Join(".", parts.Select(p => p.Trim('[', ']')));

        using var conn = _dapperContext.CreateConnection();
        if (conn is SqlConnection sqlConn)
        {
            await sqlConn.OpenAsync();
            using var cmd = sqlConn.CreateCommand();
            cmd.CommandText = "SELECT OBJECT_DEFINITION(OBJECT_ID(@SpName))";
            cmd.Parameters.Add(new SqlParameter("@SpName", SqlDbType.NVarChar, 256) { Value = clean });
            var res = await cmd.ExecuteScalarAsync();
            return res as string ?? string.Empty;
        }
        return string.Empty;
    }

    public async Task<(bool Success, string Message)> SaveOrUpdateStoredProcedureAsync(string sqlDefinition)
    {
        if (string.IsNullOrWhiteSpace(sqlDefinition))
            return (false, "Stored Procedure SQL cannot be empty.");

        var trimmed = sqlDefinition.TrimStart();
        if (!Regex.IsMatch(trimmed, @"^(CREATE\s+OR\s+ALTER|CREATE|ALTER)\s+(PROC|PROCEDURE)\b", RegexOptions.IgnoreCase))
            return (false, "SQL must start with CREATE OR ALTER PROCEDURE, CREATE PROCEDURE, or ALTER PROCEDURE.");

        try
        {
            await ExecuteSqlBatchAsync(sqlDefinition);
            return (true, "Stored Procedure updated in database successfully.");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string Message, string SpName, string SpSql, string IndexSql)> CreateSpAndIndexesAsync(
        PageDefinitionDto definition,
        bool allowWriteAndSql)
    {
        if (!allowWriteAndSql)
            return (false, "Executing SQL is only permitted in Development environment.", string.Empty, string.Empty, string.Empty);

        if (!IsValidIdentifier(definition.ModuleName) || !IsValidIdentifier(definition.TableName))
            return (false, "Module Name and Table Name must be valid SQL identifiers.", string.Empty, string.Empty, string.Empty);

        var pk = string.IsNullOrWhiteSpace(definition.PrimaryKeyColumn) ? "AutoId" : definition.PrimaryKeyColumn.Trim();
        if (!IsValidIdentifier(pk))
            return (false, "Primary Key Column must be a valid SQL identifier.", string.Empty, string.Empty, string.Empty);

        foreach (var j in definition.Joins)
        {
            if (!IsValidIdentifier(joinTableOrEmpty(j.JoinTable)) || !IsValidIdentifier(j.Alias) ||
                !IsValidIdentifier(j.LocalColumn) || !IsValidIdentifier(j.ForeignColumn))
            {
                return (false, "All Join table, alias, and key column names must be valid.", string.Empty, string.Empty, string.Empty);
            }
            foreach (var (col, alias) in GetJoinOutputColumns(j))
            {
                if (!IsValidIdentifier(col) || !IsValidIdentifier(alias))
                    return (false, $"Invalid join select column: {col}", string.Empty, string.Empty, string.Empty);
            }
        }

        foreach (var c in definition.ComputedColumns)
        {
            if (!IsValidIdentifier(c.ColumnName) || !IsSafeSqlExpression(c.SqlExpression))
                return (false, $"Invalid computed column '{c.ColumnName}'.", string.Empty, string.Empty, string.Empty);
        }

        var module = definition.ModuleName.Trim();
        var spName = $"dbo.usp_{module}_GetPaginated";
        var spSql = await BuildStoredProcedureSqlAsync(module, definition.TableName.Trim(), pk, definition.Fields, definition.Joins, definition.ComputedColumns);
        var indexSql = BuildIndexingSql(definition.TableName.Trim(), pk, definition.Fields, definition.Joins);

        try
        {
            if (!string.IsNullOrWhiteSpace(indexSql))
                await ExecuteSqlBatchAsync(indexSql);

            await ExecuteSqlBatchAsync(spSql);

            return (true, $"Stored Procedure [{spName}] and SQL Indexes created/updated successfully.", spName, spSql, indexSql);
        }
        catch (Exception ex)
        {
            return (false, ex.Message, spName, spSql, indexSql);
        }
    }

    public async Task<(bool Success, string Message, string AlterSql)> AlterTableAsync(
        PageDefinitionDto definition,
        bool allowWriteAndSql)
    {
        if (!allowWriteAndSql)
            return (false, "Executing ALTER TABLE is only permitted in Development environment.", string.Empty);

        if (!IsValidIdentifier(definition.TableName))
            return (false, "Table Name must be a valid SQL identifier.", string.Empty);

        var pk = string.IsNullOrWhiteSpace(definition.PrimaryKeyColumn) ? "AutoId" : definition.PrimaryKeyColumn.Trim();
        if (!IsValidIdentifier(pk))
            return (false, "Primary Key Column must be a valid SQL identifier.", string.Empty);

        foreach (var field in definition.Fields)
        {
            if (!IsValidIdentifier(field.ColumnName))
                return (false, $"Invalid column name: {field.ColumnName}", string.Empty);
            if (!AllowedSqlTypes.Contains(field.SqlType))
                return (false, $"Unsupported SQL type '{field.SqlType}' on column '{field.ColumnName}'.", string.Empty);
        }

        var alterSql = await BuildCreateOrAlterTableSqlAsync(definition.TableName.Trim(), pk, definition.Fields);
        var indexSql = BuildIndexingSql(definition.TableName.Trim(), pk, definition.Fields, definition.Joins);
        var combined = (alterSql + Environment.NewLine + indexSql).Trim();

        if (string.IsNullOrWhiteSpace(combined) || combined.StartsWith("-- ALTER TABLE") && !combined.Contains("ALTER TABLE [dbo].", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(indexSql))
        {
            return (true, $"Table [{definition.TableName}] is already up to date (no column changes detected).", combined);
        }

        try
        {
            await ExecuteSqlBatchAsync(combined);
            return (true, $"Table [{definition.TableName}] altered & synced in database successfully.", combined);
        }
        catch (Exception ex)
        {
            return (false, ex.Message, combined);
        }
    }
}
