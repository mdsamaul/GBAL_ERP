$(function () {
    function addFieldRow(f) {
        f = f || {
            columnName: '', label: '', sqlType: 'nvarchar(150)', inputType: 'Text',
            lookupUrl: '', quickAddUrl: '', isRequired: false, showInGrid: true, isSearchable: true
        };
        var row = `<tr>
            <td><input type="text" class="form-control form-control-sm f-col" value="${f.columnName}" placeholder="e.g. BrandName" /></td>
            <td><input type="text" class="form-control form-control-sm f-lbl" value="${f.label}" placeholder="Brand Name" /></td>
            <td>
                <select class="form-select form-select-sm f-sql">
                    <option value="nvarchar(50)" ${f.sqlType === 'nvarchar(50)' ? 'selected' : ''}>nvarchar(50)</option>
                    <option value="nvarchar(150)" ${f.sqlType === 'nvarchar(150)' ? 'selected' : ''}>nvarchar(150)</option>
                    <option value="nvarchar(500)" ${f.sqlType === 'nvarchar(500)' ? 'selected' : ''}>nvarchar(500)</option>
                    <option value="nvarchar(max)" ${f.sqlType === 'nvarchar(max)' ? 'selected' : ''}>nvarchar(max)</option>
                    <option value="int" ${f.sqlType === 'int' ? 'selected' : ''}>int</option>
                    <option value="decimal(18,2)" ${f.sqlType === 'decimal(18,2)' ? 'selected' : ''}>decimal(18,2)</option>
                    <option value="bit" ${f.sqlType === 'bit' ? 'selected' : ''}>bit</option>
                    <option value="datetime" ${f.sqlType === 'datetime' ? 'selected' : ''}>datetime</option>
                </select>
            </td>
            <td>
                <select class="form-select form-select-sm f-input">
                    <option value="Text" ${f.inputType === 'Text' ? 'selected' : ''}>Text</option>
                    <option value="Number" ${f.inputType === 'Number' ? 'selected' : ''}>Number</option>
                    <option value="Decimal" ${f.inputType === 'Decimal' ? 'selected' : ''}>Decimal</option>
                    <option value="Date" ${f.inputType === 'Date' ? 'selected' : ''}>Date (Flatpickr)</option>
                    <option value="SingleDropdown" ${f.inputType === 'SingleDropdown' ? 'selected' : ''}>Single Dropdown</option>
                    <option value="MultiDropdown" ${f.inputType === 'MultiDropdown' ? 'selected' : ''}>Multi Dropdown</option>
                    <option value="Checkbox" ${f.inputType === 'Checkbox' ? 'selected' : ''}>Checkbox</option>
                </select>
            </td>
            <td><input type="text" class="form-control form-control-sm f-lookup" value="${f.lookupUrl || ''}" placeholder="/Lookup/Companies" /></td>
            <td><input type="text" class="form-control form-control-sm f-quick" value="${f.quickAddUrl || ''}" placeholder="/Companies" /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-req" ${f.isRequired ? 'checked' : ''} /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-grid" ${f.showInGrid ? 'checked' : ''} /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-search" ${f.isSearchable ? 'checked' : ''} /></td>
            <td><button type="button" class="btn btn-sm btn-outline-danger js-remove-row">&times;</button></td>
        </tr>`;
        $('#fieldsTable tbody').append(row);
    }

    function addJoinRow(j) {
        j = j || { joinType: 'LEFT JOIN', joinTable: '', alias: 'j1', localColumn: '', foreignColumn: '', selectColumn: '', selectAlias: '' };
        var row = `<tr>
            <td>
                <select class="form-select form-select-sm j-type">
                    <option value="LEFT JOIN">LEFT JOIN</option>
                    <option value="INNER JOIN">INNER JOIN</option>
                </select>
            </td>
            <td><input type="text" class="form-control form-control-sm j-table" value="${j.joinTable}" placeholder="Core_Company" /></td>
            <td><input type="text" class="form-control form-control-sm j-alias" value="${j.alias}" placeholder="c" /></td>
            <td><input type="text" class="form-control form-control-sm j-local" value="${j.localColumn}" placeholder="CompanyCode" /></td>
            <td><input type="text" class="form-control form-control-sm j-foreign" value="${j.foreignColumn}" placeholder="CompanyCode" /></td>
            <td><input type="text" class="form-control form-control-sm j-sel" value="${j.selectColumn}" placeholder="CompanyName" /></td>
            <td><input type="text" class="form-control form-control-sm j-selalias" value="${j.selectAlias}" placeholder="CompanyName" /></td>
            <td><button type="button" class="btn btn-sm btn-outline-danger js-remove-row">&times;</button></td>
        </tr>`;
        $('#joinsTable tbody').append(row);
    }

    addFieldRow({ columnName: 'BrandName', label: 'Brand Name', sqlType: 'nvarchar(150)', inputType: 'Text', isRequired: true, showInGrid: true, isSearchable: true });
    addFieldRow({ columnName: 'CompanyCode', label: 'Company', sqlType: 'nvarchar(50)', inputType: 'SingleDropdown', lookupUrl: '/Lookup/Companies', quickAddUrl: '/Companies', isRequired: false, showInGrid: true, isSearchable: false });

    $('#btnAddField').on('click', function () { addFieldRow(); });
    $('#btnAddJoin').on('click', function () { addJoinRow(); });
    $(document).on('click', '.js-remove-row', function () { $(this).closest('tr').remove(); });

    $('#btnLoadTableSchema').on('click', function () {
        var tableName = $('#TableName').val().trim();
        if (!tableName) {
            toastr.warning('Please enter or select an existing SQL Table Name.');
            return;
        }
        $.get('/PageBuilder/GetTableSchema', { tableName: tableName }, function (res) {
            if (!res || !res.fields || res.fields.length === 0) {
                toastr.info('Table not found in DB yet (new table will be created on Generate).');
                return;
            }
            $('#PrimaryKeyColumn').val(res.primaryKey || 'AutoId');
            $('#fieldsTable tbody').empty();
            res.fields.forEach(function (f) { addFieldRow(f); });
            toastr.success('Loaded ' + res.fields.length + ' columns from ' + tableName + ' (PK: ' + res.primaryKey + ').');
        });
    });

    function collectPayload(executeSql, writeFiles) {
        var fields = [];
        $('#fieldsTable tbody tr').each(function () {
            var $r = $(this);
            var col = $r.find('.f-col').val().trim();
            if (!col) return;
            fields.push({
                columnName: col,
                label: $r.find('.f-lbl').val().trim() || col,
                sqlType: $r.find('.f-sql').val(),
                inputType: $r.find('.f-input').val(),
                lookupUrl: $r.find('.f-lookup').val().trim(),
                quickAddUrl: $r.find('.f-quick').val().trim(),
                isRequired: $r.find('.f-req').is(':checked'),
                showInGrid: $r.find('.f-grid').is(':checked'),
                isSearchable: $r.find('.f-search').is(':checked'),
                isSortable: true
            });
        });

        var joins = [];
        $('#joinsTable tbody tr').each(function () {
            var $r = $(this);
            var jt = $r.find('.j-table').val().trim();
            if (!jt) return;
            joins.push({
                joinType: $r.find('.j-type').val(),
                joinTable: jt,
                alias: $r.find('.j-alias').val().trim(),
                localColumn: $r.find('.j-local').val().trim(),
                foreignColumn: $r.find('.j-foreign').val().trim(),
                selectColumn: $r.find('.j-sel').val().trim(),
                selectAlias: $r.find('.j-selalias').val().trim()
            });
        });

        return {
            moduleName: $('#ModuleName').val().trim(),
            pageTitle: $('#PageTitle').val().trim(),
            tableName: $('#TableName').val().trim(),
            primaryKeyColumn: $('#PrimaryKeyColumn').val().trim() || 'AutoId',
            menuParentId: $('#MenuParentId').val(),
            menuTitle: $('#MenuTitle').val().trim(),
            menuIcon: $('#MenuIcon').val().trim(),
            createMenu: $('#CreateMenu').is(':checked'),
            executeSqlOnDb: executeSql,
            writeFilesToProject: writeFiles,
            fields: fields,
            joins: joins
        };
    }

    function runGenerate(executeSql, writeFiles) {
        var payload = collectPayload(executeSql, writeFiles);
        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/PageBuilder/Generate',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: JSON.stringify(payload),
            success: function (res) {
                if (!res.success) {
                    toastr.error(res.message || 'Generation failed.');
                    return;
                }
                toastr.success(res.message);
                $('#outSql').text(res.sqlScript);
                $('#outSp').text(res.storedProcedureScript);
                $('#outEntity').text(res.entityCode);
                $('#outVm').text(res.viewModelCode);
                $('#outIface').text(res.interfaceCode);
                $('#outSvc').text(res.serviceCode);
                $('#outCtrl').text(res.controllerCode);
                $('#outViews').text(res.indexViewCode + '\n\n--- _Setup.cshtml ---\n' + res.setupViewCode + '\n\n--- _Grid.cshtml ---\n' + res.gridViewCode);
                $('#outJs').text(res.jsCode);
                $('#outputCard').show();
            },
            error: function (xhr) {
                toastr.error('Request failed: ' + xhr.status);
            }
        });
    }

    $('#btnPreviewGenerate').on('click', function () { runGenerate(false, false); });
    $('#btnGenerateAndApply').on('click', function () { runGenerate(true, true); });
});
