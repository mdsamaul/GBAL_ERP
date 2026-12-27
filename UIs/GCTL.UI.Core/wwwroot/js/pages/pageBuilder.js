$(function () {
    var isNewTableMode = false;
    var tableColumnsCache = {};
    var allDbTables = Array.isArray(window.pbAllTables) ? window.pbAllTables : [];
    var pkGridState = { headAlign: 'center', bodyAlign: 'center', isEditLink: true };

    function toModuleName(tableName) {
        if (!tableName) return '';
        var clean = tableName.indexOf('_') >= 0 ? tableName.substring(tableName.lastIndexOf('_') + 1) : tableName;
        return clean.charAt(0).toUpperCase() + clean.slice(1);
    }

    function toTitle(name) {
        return (name || '').replace(/([a-z])([A-Z])/g, '$1 $2').trim();
    }

    function getMainTableColumns() {
        var cols = [];
        var pk = $('#PrimaryKeyColumn').val().trim();
        if (pk) cols.push(pk);
        $('#fieldsTable tbody tr').each(function () {
            var c = $(this).find('.f-col').val().trim();
            if (c && cols.indexOf(c) === -1) cols.push(c);
        });
        return cols;
    }

    function fetchTableColumns(tableName, cb) {
        if (!tableName) {
            cb([]);
            return;
        }
        if (tableColumnsCache[tableName]) {
            cb(tableColumnsCache[tableName]);
            return;
        }
        $.get('/PageBuilder/GetTableColumns', { tableName: tableName }, function (cols) {
            tableColumnsCache[tableName] = Array.isArray(cols) ? cols : [];
            cb(tableColumnsCache[tableName]);
        }).fail(function () {
            cb([]);
        });
    }

    function initSharedDropdownsIn($container, force) {
        if (typeof window.initCustomDropdowns === 'function') {
            window.initCustomDropdowns($container, !!force);
        }
    }

    function initSharedDatePickersIn($container) {
        if (typeof flatpickr === 'function') {
            $container.find('.custom-datepicker').each(function () {
                if (!this._flatpickr) {
                    flatpickr(this, { dateFormat: 'Y-m-d', allowInput: true });
                }
            });
        }
    }

    function populateColumnSelect($sel, cols, selectedVal, placeholder) {
        var cur = selectedVal || $sel.val() || '';
        $sel.empty();
        $sel.append(`<option value="">${placeholder || '-- Column --'}</option>`);
        (cols || []).forEach(function (c) {
            var sel = c.toLowerCase() === cur.toLowerCase() ? 'selected' : '';
            $sel.append(`<option value="${c}" ${sel}>${c}</option>`);
        });
        initSharedDropdownsIn($sel.parent(), true);
    }

    function addFieldRow(f) {
        f = f || {
            columnName: '', label: '', sqlType: 'nvarchar(150)', inputType: 'Text',
            colWidth: 6, heightPx: 36, lookupUrl: '', quickAddUrl: '',
            showQuickAddPlus: false, isReadOnly: false, isHidden: false,
            isRequired: false, showInGrid: true, isSearchable: true
        };
        var colW = Math.min(12, Math.max(1, parseInt(f.colWidth || 6, 10)));
        var hPx = Math.min(300, Math.max(28, parseInt(f.heightPx || 36, 10)));
        var isDrop = f.inputType === 'SingleDropdown' || f.inputType === 'MultiDropdown';
        var showPlus = f.showQuickAddPlus === true || (isDrop && !!f.quickAddUrl);

        var row = $(`<tr>
            <td><input type="text" class="form-control form-control-sm f-col" value="${f.columnName || ''}" placeholder="e.g. BrandName" /></td>
            <td><input type="text" class="form-control form-control-sm f-lbl" value="${f.label || ''}" placeholder="Brand Name" /></td>
            <td>
                <select class="form-select form-select-sm f-sql custom-select-single" data-placeholder="SQL Type">
                    <option value="nvarchar(50)" ${f.sqlType === 'nvarchar(50)' ? 'selected' : ''}>nvarchar(50)</option>
                    <option value="nvarchar(100)" ${f.sqlType === 'nvarchar(100)' ? 'selected' : ''}>nvarchar(100)</option>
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
                <select class="form-select form-select-sm f-input custom-select-single" data-placeholder="Input Control">
                    <option value="Text" ${f.inputType === 'Text' ? 'selected' : ''}>Text</option>
                    <option value="Number" ${f.inputType === 'Number' ? 'selected' : ''}>Number</option>
                    <option value="Decimal" ${f.inputType === 'Decimal' ? 'selected' : ''}>Decimal</option>
                    <option value="Date" ${f.inputType === 'Date' ? 'selected' : ''}>Date (Flatpickr)</option>
                    <option value="SingleDropdown" ${f.inputType === 'SingleDropdown' ? 'selected' : ''}>Single Dropdown</option>
                    <option value="MultiDropdown" ${f.inputType === 'MultiDropdown' ? 'selected' : ''}>Multi Dropdown</option>
                    <option value="Checkbox" ${f.inputType === 'Checkbox' ? 'selected' : ''}>Checkbox</option>
                    <option value="TextArea" ${f.inputType === 'TextArea' ? 'selected' : ''}>TextArea</option>
                </select>
            </td>
            <td><input type="number" min="1" max="12" class="form-control form-control-sm f-colw" value="${colW}" /></td>
            <td><input type="number" min="28" max="300" class="form-control form-control-sm f-height" value="${hPx}" /></td>
            <td><input type="text" class="form-control form-control-sm f-lookup" value="${f.lookupUrl || ''}" placeholder="/Lookup/Companies" /></td>
            <td><input type="text" class="form-control form-control-sm f-quick" value="${f.quickAddUrl || ''}" placeholder="/Companies" /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-plus" ${showPlus ? 'checked' : ''} /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-readonly" ${f.isReadOnly ? 'checked' : ''} /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-hidden" ${f.isHidden ? 'checked' : ''} /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-req" ${f.isRequired ? 'checked' : ''} /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-grid" ${f.showInGrid !== false ? 'checked' : ''} /></td>
            <td>
                <select class="form-select form-select-sm f-head-align custom-select-single" data-placeholder="Head">
                    <option value="left" ${(f.gridHeadAlign || 'left') === 'left' ? 'selected' : ''}>Left</option>
                    <option value="center" ${f.gridHeadAlign === 'center' ? 'selected' : ''}>Center</option>
                    <option value="right" ${f.gridHeadAlign === 'right' ? 'selected' : ''}>Right</option>
                </select>
            </td>
            <td>
                <select class="form-select form-select-sm f-body-align custom-select-single" data-placeholder="Body">
                    <option value="left" ${(f.gridBodyAlign || 'left') === 'left' ? 'selected' : ''}>Left</option>
                    <option value="center" ${f.gridBodyAlign === 'center' ? 'selected' : ''}>Center</option>
                    <option value="right" ${f.gridBodyAlign === 'right' ? 'selected' : ''}>Right</option>
                </select>
            </td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-editlink" ${f.isEditLink ? 'checked' : ''} /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input f-search" ${f.isSearchable !== false ? 'checked' : ''} /></td>
            <td><button type="button" class="btn btn-sm btn-outline-danger js-remove-row">&times;</button></td>
        </tr>`);
        $('#fieldsTable tbody').append(row);
        initSharedDropdownsIn(row, true);
        refreshAllJoinSourceColumns();
        renderVisualDesigner();
    }

    function buildSourceOptionsHtml(selectedAlias, excludeIndex) {
        var mainTbl = (isNewTableMode ? $('#TableName').val().trim() : ($('#TableNameSelect').val() || $('#TableName').val().trim())) || 'MainTable';
        var html = `<option value="t" ${(!selectedAlias || selectedAlias === 't') ? 'selected' : ''}>t (${mainTbl})</option>`;
        $('#joinsTable tbody tr').each(function (i) {
            if (i >= excludeIndex) return;
            var al = $(this).find('.j-alias').val().trim();
            var jt = $(this).find('.j-table').val();
            if (al && jt) {
                html += `<option value="${al}" ${selectedAlias === al ? 'selected' : ''}>${al} (${jt})</option>`;
            }
        });
        return html;
    }

    function buildTableOptionsHtml(selectedTable) {
        var html = '<option value="">-- Select Join Table --</option>';
        allDbTables.forEach(function (t) {
            var sel = selectedTable && t.toLowerCase() === selectedTable.toLowerCase() ? 'selected' : '';
            html += `<option value="${t}" ${sel}>${t}</option>`;
        });
        return html;
    }

    function refreshAllJoinSourceColumns() {
        $('#joinsTable tbody tr').each(function (idx) {
            var $r = $(this);
            var srcAlias = $r.find('.j-src').val() || 't';
            $r.find('.j-src').html(buildSourceOptionsHtml(srcAlias, idx));

            var curLocal = $r.find('.j-local').val();
            if (srcAlias === 't') {
                populateColumnSelect($r.find('.j-local'), getMainTableColumns(), curLocal, '-- Local Col --');
            } else {
                var srcTable = null;
                $('#joinsTable tbody tr').each(function () {
                    if ($(this).find('.j-alias').val().trim() === srcAlias) {
                        srcTable = $(this).find('.j-table').val();
                    }
                });
                if (srcTable) {
                    fetchTableColumns(srcTable, function (cols) {
                        populateColumnSelect($r.find('.j-local'), cols, curLocal, '-- Local Col --');
                    });
                }
            }
        });
        renderJoinSqlPreview();
        refreshCalcColumnPickers();
    }

    function getJoinSelectedColsArray($r) {
        var val = $r.find('.j-sel').val();
        if (Array.isArray(val)) return val.filter(function (x) { return !!x; });
        return val ? [val] : [];
    }

    function getJoinOutputColumnsForRow($r) {
        var cols = getJoinSelectedColsArray($r);
        var singleAlias = $r.find('.j-selalias').val().trim();
        if (cols.length === 1 && singleAlias) {
            return [{ col: cols[0], alias: singleAlias }];
        }
        return cols.map(function (c) { return { col: c, alias: c }; });
    }

    function populateMultiColumnSelect($sel, cols, selectedArr, placeholder) {
        var arr = Array.isArray(selectedArr) ? selectedArr : (selectedArr ? [selectedArr] : []);
        var lowerSet = arr.map(function (x) { return String(x).toLowerCase(); });
        $sel.empty();
        (cols || []).forEach(function (c) {
            var sel = lowerSet.indexOf(c.toLowerCase()) >= 0 ? 'selected' : '';
            $sel.append(`<option value="${c}" ${sel}>${c}</option>`);
        });
        initSharedDropdownsIn($sel.parent(), true);
    }

    function refreshCalcColumnPickers() {
        var options = [];
        var pk = $('#PrimaryKeyColumn').val().trim() || 'AutoId';
        options.push({ val: 't.[' + pk + ']', text: 't.' + pk });
        $('#fieldsTable tbody tr').each(function () {
            var c = $(this).find('.f-col').val().trim();
            if (c) options.push({ val: 't.[' + c + ']', text: 't.' + c });
        });
        $('#joinsTable tbody tr').each(function () {
            var $r = $(this);
            var al = $r.find('.j-alias').val().trim() || 'j1';
            getJoinSelectedColsArray($r).forEach(function (c) {
                options.push({ val: al + '.[' + c + ']', text: al + '.' + c });
            });
        });

        ['#calcCol1', '#calcCol2'].forEach(function (selId) {
            var $s = $(selId);
            var prev = $s.val();
            $s.empty().append('<option value="">-- Column --</option>');
            options.forEach(function (o) {
                $s.append(`<option value="${o.val}" ${prev === o.val ? 'selected' : ''}>${o.text}</option>`);
            });
            initSharedDropdownsIn($s.parent(), true);
        });
    }

    function addComputedColRow(c) {
        c = c || {
            columnName: '', label: '', dataType: 'nvarchar(250)',
            sqlExpression: '', linqExpression: '', showInGrid: true,
            gridHeadAlign: 'left', gridBodyAlign: 'left'
        };
        var row = $(`<tr>
            <td><input type="text" class="form-control form-control-sm c-name" value="${c.columnName || ''}" placeholder="e.g. TotalAmount" /></td>
            <td><input type="text" class="form-control form-control-sm c-lbl" value="${c.label || ''}" placeholder="Total Amount" /></td>
            <td>
                <select class="form-select form-select-sm c-type custom-select-single" data-placeholder="Type">
                    <option value="nvarchar(250)" ${c.dataType === 'nvarchar(250)' ? 'selected' : ''}>nvarchar(250)</option>
                    <option value="decimal(18,2)" ${c.dataType === 'decimal(18,2)' ? 'selected' : ''}>decimal(18,2)</option>
                    <option value="int" ${c.dataType === 'int' ? 'selected' : ''}>int</option>
                </select>
            </td>
            <td><input type="text" class="form-control form-control-sm c-sql font-monospace" value="${(c.sqlExpression || '').replace(/"/g, '&quot;')}" placeholder="ISNULL(t.[Qty],0) * ISNULL(t.[Price],0)" /></td>
            <td><input type="text" class="form-control form-control-sm c-linq font-monospace" value="${(c.linqExpression || '').replace(/"/g, '&quot;')}" placeholder="(t.Qty ?? 0) * (t.Price ?? 0)" /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input c-grid" ${c.showInGrid !== false ? 'checked' : ''} /></td>
            <td>
                <select class="form-select form-select-sm c-head-align custom-select-single" data-placeholder="Head">
                    <option value="left" ${(c.gridHeadAlign || 'left') === 'left' ? 'selected' : ''}>Left</option>
                    <option value="center" ${c.gridHeadAlign === 'center' ? 'selected' : ''}>Center</option>
                    <option value="right" ${c.gridHeadAlign === 'right' ? 'selected' : ''}>Right</option>
                </select>
            </td>
            <td>
                <select class="form-select form-select-sm c-body-align custom-select-single" data-placeholder="Body">
                    <option value="left" ${(c.gridBodyAlign || 'left') === 'left' ? 'selected' : ''}>Left</option>
                    <option value="center" ${c.gridBodyAlign === 'center' ? 'selected' : ''}>Center</option>
                    <option value="right" ${c.gridBodyAlign === 'right' ? 'selected' : ''}>Right</option>
                </select>
            </td>
            <td><button type="button" class="btn btn-sm btn-outline-danger js-remove-row">&times;</button></td>
        </tr>`);
        $('#computedColsTable tbody').append(row);
        initSharedDropdownsIn(row, true);
        renderJoinSqlPreview();
        renderVisualGridPreview();
    }

    function renderJoinSqlPreview() {
        var mainTbl = (isNewTableMode ? $('#TableName').val().trim() : ($('#TableNameSelect').val() || $('#TableName').val().trim())) || 'MainTable';
        var lines = [];
        var idxLines = [];
        $('#joinsTable tbody tr').each(function () {
            var $r = $(this);
            var jt = $r.find('.j-table').val();
            var jtype = $r.find('.j-type').val() || 'LEFT JOIN';
            var src = $r.find('.j-src').val() || 't';
            var al = $r.find('.j-alias').val().trim() || 'j1';
            var lc = $r.find('.j-local').val() || '';
            var fc = $r.find('.j-foreign').val() || '';
            var outCols = getJoinOutputColumnsForRow($r);
            var selText = outCols.map(function (o) { return `${al}.[${o.col}] AS [${o.alias}]`; }).join(', ');
            if (jt && lc && fc) {
                lines.push(`${jtype} [dbo].[${jt}] ${al} ON ${src}.[${lc}] = ${al}.[${fc}]${selText ? '  -- SELECT ' + selText : ''}`);
                var firstCol = outCols.length > 0 ? outCols[0].col : '';
                idxLines.push(`CREATE NONCLUSTERED INDEX [IX_${jt}_${fc}] ON [dbo].[${jt}] ([${fc}])${firstCol && firstCol !== fc ? ' INCLUDE ([' + firstCol + '])' : ''};`);
            }
        });
        var calcLines = [];
        $('#computedColsTable tbody tr').each(function () {
            var $c = $(this);
            var nm = $c.find('.c-name').val().trim();
            var ex = $c.find('.c-sql').val().trim();
            if (nm && ex) calcLines.push(`(${ex}) AS [${nm}]`);
        });
        if (lines.length === 0 && calcLines.length === 0) {
            $('#joinSqlPreview').hide().text('');
        } else {
            var preview = `FROM [dbo].[${mainTbl}] t\n` + lines.join('\n');
            if (calcLines.length > 0) preview += `\n\n-- Calculated / Combined:\n` + calcLines.join(',\n');
            if (idxLines.length > 0) preview += `\n\n-- Auto Indexes:\n` + idxLines.join('\n');
            $('#joinSqlPreview').show().text(preview);
        }
    }

    function addJoinRow(j) {
        var idx = $('#joinsTable tbody tr').length;
        j = j || {
            joinType: 'LEFT JOIN',
            sourceAlias: 't',
            joinTable: '',
            alias: 'j' + (idx + 1),
            localColumn: '',
            foreignColumn: '',
            selectColumn: '',
            selectAlias: ''
        };

        var row = $(`<tr>
            <td>
                <select class="form-select form-select-sm j-type custom-select-single" data-placeholder="Join Type">
                    <option value="LEFT JOIN" ${j.joinType === 'LEFT JOIN' ? 'selected' : ''}>LEFT JOIN</option>
                    <option value="INNER JOIN" ${j.joinType === 'INNER JOIN' ? 'selected' : ''}>INNER JOIN</option>
                    <option value="RIGHT JOIN" ${j.joinType === 'RIGHT JOIN' ? 'selected' : ''}>RIGHT JOIN</option>
                </select>
            </td>
            <td><select class="form-select form-select-sm j-src custom-select-single" data-placeholder="From Table">${buildSourceOptionsHtml(j.sourceAlias || 't', idx)}</select></td>
            <td><select class="form-select form-select-sm j-local custom-select-single" data-placeholder="Local Col"></select></td>
            <td><select class="form-select form-select-sm j-table custom-select-single" data-placeholder="Join Table">${buildTableOptionsHtml(j.joinTable)}</select></td>
            <td><input type="text" class="form-control form-control-sm j-alias" value="${j.alias || ('j' + (idx + 1))}" placeholder="j1" /></td>
            <td><select class="form-select form-select-sm j-foreign custom-select-single" data-placeholder="Foreign Col"></select></td>
            <td><select multiple="multiple" class="form-select form-select-sm j-sel custom-select-multi" data-placeholder="Select Columns"></select></td>
            <td><input type="text" class="form-control form-control-sm j-selalias" value="${j.selectAlias || ''}" placeholder="Alias (if 1 col)" /></td>
            <td class="text-center"><input type="checkbox" class="form-check-input j-grid" ${j.showInGrid !== false ? 'checked' : ''} /></td>
            <td><button type="button" class="btn btn-sm btn-outline-danger js-remove-row">&times;</button></td>
        </tr>`);

        $('#joinsTable tbody').append(row);
        initSharedDropdownsIn(row, true);
        populateColumnSelect(row.find('.j-local'), getMainTableColumns(), j.localColumn, '-- Local Col --');

        var selColsInit = (Array.isArray(j.selectColumns) && j.selectColumns.length > 0)
            ? j.selectColumns
            : (j.selectColumn ? [j.selectColumn] : []);

        if (j.joinTable) {
            fetchTableColumns(j.joinTable, function (cols) {
                populateColumnSelect(row.find('.j-foreign'), cols, j.foreignColumn, '-- Foreign Col --');
                populateMultiColumnSelect(row.find('.j-sel'), cols, selColsInit, '-- Select Cols --');
                renderJoinSqlPreview();
                renderVisualGridPreview();
                refreshCalcColumnPickers();
            });
        } else {
            populateColumnSelect(row.find('.j-foreign'), [], '', '-- Foreign Col --');
            populateMultiColumnSelect(row.find('.j-sel'), [], [], '-- Select Cols --');
        }

        renderJoinSqlPreview();
        renderVisualGridPreview();
    }

    // Cascading handlers for Joins dropdowns
    $(document).on('change', '#joinsTable .j-src', function () {
        refreshAllJoinSourceColumns();
    });

    $(document).on('change', '#joinsTable .j-table', function () {
        var $r = $(this).closest('tr');
        var joinTbl = $(this).val();
        var localCol = $r.find('.j-local').val() || '';

        fetchTableColumns(joinTbl, function (cols) {
            var matchedForeign = '';
            if (localCol) {
                matchedForeign = cols.find(function (c) { return c.toLowerCase() === localCol.toLowerCase(); }) || '';
            }
            if (!matchedForeign && cols.length > 0) matchedForeign = cols[0];

            var suggestedSelect = cols.find(function (c) {
                return /name|title|description/i.test(c);
            }) || cols[Math.min(1, cols.length - 1)] || '';

            populateColumnSelect($r.find('.j-foreign'), cols, matchedForeign, '-- Foreign Col --');
            populateMultiColumnSelect($r.find('.j-sel'), cols, suggestedSelect ? [suggestedSelect] : [], '-- Select Cols --');
            if (suggestedSelect && !$r.find('.j-selalias').val().trim()) {
                $r.find('.j-selalias').val(suggestedSelect);
            }
            refreshAllJoinSourceColumns();
            renderVisualGridPreview();
            refreshCalcColumnPickers();
        });
    });

    $(document).on('change', '#joinsTable .j-local', function () {
        var $r = $(this).closest('tr');
        var localCol = $(this).val() || '';
        var joinTbl = $r.find('.j-table').val();
        if (joinTbl && localCol) {
            fetchTableColumns(joinTbl, function (cols) {
                var match = cols.find(function (c) { return c.toLowerCase() === localCol.toLowerCase(); });
                if (match) $r.find('.j-foreign').val(match).trigger('change');
                renderJoinSqlPreview();
            });
        } else {
            renderJoinSqlPreview();
        }
    });

    $(document).on('change', '#joinsTable .j-sel', function () {
        var $r = $(this).closest('tr');
        var selArr = getJoinSelectedColsArray($r);
        if (selArr.length === 1) {
            $r.find('.j-selalias').val(selArr[0]);
        } else if (selArr.length > 1) {
            $r.find('.j-selalias').val('');
        }
        renderJoinSqlPreview();
        renderVisualGridPreview();
        refreshCalcColumnPickers();
    });

    $(document).on('change keyup', '#joinsTable .j-type, #joinsTable .j-foreign, #joinsTable .j-alias, #joinsTable .j-selalias, #joinsTable .j-grid', function () {
        renderJoinSqlPreview();
        renderVisualGridPreview();
        refreshCalcColumnPickers();
    });

    $('#btnAddComputedCol').on('click', function () { addComputedColRow(); });
    $('#btnQuickAddCalc').on('click', function () {
        var c1 = $('#calcCol1').val();
        var op = $('#calcOp').val();
        var c2 = $('#calcCol2').val();
        if (!c1 || !c2) {
            toastr.warning('Please select both Column 1 and Column 2.');
            return;
        }
        var clean1 = c1.replace(/^[^\.]+\./, '').replace(/[\[\]]/g, '');
        var clean2 = c2.replace(/^[^\.]+\./, '').replace(/[\[\]]/g, '');
        var linq1 = c1.replace(/[\[\]]/g, '');
        var linq2 = c2.replace(/[\[\]]/g, '');

        if (op === 'CONCAT') {
            addComputedColRow({
                columnName: clean1 + clean2,
                label: toTitle(clean1) + ' ' + toTitle(clean2),
                dataType: 'nvarchar(250)',
                sqlExpression: `CONCAT(${c1}, ' ', ${c2})`,
                linqExpression: `(${linq1} + " " + ${linq2})`,
                showInGrid: true,
                gridHeadAlign: 'left',
                gridBodyAlign: 'left'
            });
        } else {
            var opName = op === '+' ? 'Total' : (op === '-' ? 'Net' : (op === '*' ? 'Amount' : 'Ratio'));
            addComputedColRow({
                columnName: clean1 + opName,
                label: toTitle(clean1) + ' ' + opName,
                dataType: 'decimal(18,2)',
                sqlExpression: `ISNULL(${c1}, 0) ${op} ISNULL(${c2}, 0)`,
                linqExpression: `((${linq1} ?? 0) ${op} (${linq2} ?? 0))`,
                showInGrid: true,
                gridHeadAlign: 'right',
                gridBodyAlign: 'right'
            });
        }
    });

    $(document).on('change keyup', '#computedColsTable input, #computedColsTable select', function () {
        renderJoinSqlPreview();
        renderVisualGridPreview();
    });

    function renderVisualDesigner() {
        var $row = $('#visualFormRow');
        $row.empty();

        $('#fieldsTable tbody tr').each(function (idx) {
            var $tr = $(this);
            var col = $tr.find('.f-col').val().trim() || ('Field' + (idx + 1));
            var lbl = $tr.find('.f-lbl').val().trim() || col;
            var inputType = $tr.find('.f-input').val();
            var colW = Math.min(12, Math.max(1, parseInt($tr.find('.f-colw').val() || 6, 10)));
            var hPx = Math.min(300, Math.max(28, parseInt($tr.find('.f-height').val() || 36, 10)));
            var isReq = $tr.find('.f-req').is(':checked');
            var isRo = $tr.find('.f-readonly').is(':checked');
            var isHid = $tr.find('.f-hidden').is(':checked');
            var showPlus = $tr.find('.f-plus').is(':checked');
            var quickUrl = $tr.find('.f-quick').val().trim();

            var plusHtml = (showPlus || quickUrl)
                ? `<button type="button" class="btn btn-link btn-sm p-0 text-primary" title="Quick Add (${quickUrl || 'Modal'})"><i class="fas fa-plus-circle"></i></button>`
                : '';

            var roBadge = isRo ? `<span class="badge bg-secondary" title="ReadOnly"><i class="fas fa-lock"></i></span>` : '';
            var hidBadge = isHid ? `<span class="badge bg-dark" title="Hidden in form"><i class="fas fa-eye-slash"></i> Hidden</span>` : '';
            var roAttr = isRo ? 'readonly disabled' : 'readonly';

            var controlHtml = '';
            if (inputType === 'SingleDropdown' || inputType === 'MultiDropdown') {
                controlHtml = `<select class="form-select form-select-sm" disabled style="height:${hPx}px;"><option>-- Select ${lbl} (${inputType === 'MultiDropdown' ? 'Multi' : 'Single'}) --</option></select>`;
            } else if (inputType === 'Date') {
                controlHtml = `<div class="input-group input-group-sm" style="height:${hPx}px;"><input type="text" class="form-control custom-datepicker" ${isRo ? 'disabled' : ''} placeholder="YYYY-MM-DD (Flatpickr)" style="height:${hPx}px;" /><span class="input-group-text"><i class="fas fa-calendar-alt"></i></span></div>`;
            } else if (inputType === 'Checkbox') {
                controlHtml = `<div class="form-check pt-1" style="min-height:${hPx}px;"><input class="form-check-input" type="checkbox" checked disabled /> <label class="form-check-label small">${lbl}</label></div>`;
            } else if (inputType === 'TextArea') {
                controlHtml = `<textarea class="form-control form-control-sm" ${roAttr} placeholder="${lbl}..." style="height:${hPx}px;"></textarea>`;
            } else if (inputType === 'Number' || inputType === 'Decimal') {
                controlHtml = `<input type="number" class="form-control form-control-sm" ${roAttr} placeholder="0${inputType === 'Decimal' ? '.00' : ''}" style="height:${hPx}px;" />`;
            } else {
                controlHtml = `<input type="text" class="form-control form-control-sm" ${roAttr} placeholder="Enter ${lbl}" style="height:${hPx}px;" />`;
            }

            var reqMark = isReq ? '<span class="text-danger">*</span>' : '';
            var hiddenStyle = isHid ? 'opacity: 0.45; border-style: dashed;' : '';
            var card = $(`
                <div class="col-md-${colW} pb-field-col" data-row-index="${idx}">
                    <div class="pb-field-card" style="${hiddenStyle}">
                        <div class="d-flex justify-content-between align-items-center mb-1">
                            <span class="small fw-semibold pb-drag-handle" style="cursor: move;" title="Drag to reorder field">
                                <i class="fas fa-grip-vertical text-muted me-1"></i>${lbl} ${reqMark}
                            </span>
                            <div class="d-flex align-items-center gap-1">
                                ${hidBadge}
                                ${roBadge}
                                ${plusHtml}
                                <span class="pb-dim-badge js-dim-label">col-${colW} | ${hPx}px</span>
                            </div>
                        </div>
                        ${controlHtml}
                        <div class="pb-resize-right" title="Drag left/right to resize width (col-md-1..12)"></div>
                        <div class="pb-resize-bottom" title="Drag up/down to resize height (px)"></div>
                        <div class="pb-resize-corner" title="Drag corner to resize width & height"></div>
                    </div>
                </div>
            `);
            $row.append(card);
        });

        if ($.fn.sortable) {
            if ($row.hasClass('ui-sortable')) {
                $row.sortable('destroy');
            }
            $row.sortable({
                handle: '.pb-drag-handle',
                tolerance: 'pointer',
                update: function () {
                    var $tbody = $('#fieldsTable tbody');
                    var rows = $tbody.find('tr').toArray();
                    var newOrder = [];
                    $row.find('.pb-field-col').each(function () {
                        var oldIdx = parseInt($(this).attr('data-row-index'), 10);
                        if (rows[oldIdx]) newOrder.push(rows[oldIdx]);
                    });
                    $tbody.empty().append(newOrder);
                    renderVisualDesigner();
                }
            });
        }

        renderVisualGridPreview();
        initSharedDatePickersIn($row);
    }

    function alignToClass(align) {
        if (align === 'center') return 'text-center';
        if (align === 'right') return 'text-end';
        return 'text-start';
    }

    function renderVisualGridPreview() {
        var pk = $('#PrimaryKeyColumn').val().trim() || 'AutoId';
        var mode = $('#QueryMode').val() || 'SP';
        var spName = $('#LinkedSpName').val().trim();
        var gridPos = $('#GridPosition').val() || 'Right';
        $('#gridQueryModeBadge').text(
            (gridPos === 'Bottom' ? 'Bottom | ' : 'Right | ') +
            (mode === 'LINQ'
                ? 'LINQ Join'
                : ('SP' + (spName ? ': ' + spName : '')))
        );

        var headAlign = $('#GridHeaderAlign').val() || 'left';
        var bodyAlign = $('#GridBodyAlign').val() || 'left';
        var isBold = $('#GridHeaderBold').is(':checked');
        var isItalic = $('#GridHeaderItalic').is(':checked');
        var textColor = $('#GridHeaderTextColor').val() || '#0f172a';
        var bgType = $('#GridHeaderBgType').val() || 'Solid';
        var bg1 = $('#GridHeaderBgColor').val() || '#f8fafc';
        var bg2 = $('#GridHeaderGradientEnd').val() || '#dbeafe';
        var bgCss = bgType === 'Gradient' ? ('linear-gradient(135deg, ' + bg1 + ', ' + bg2 + ')') : bg1;
        var thStyle = `background:${bgCss} !important; color:${textColor} !important; font-weight:${isBold ? '700' : '400'}; font-style:${isItalic ? 'italic' : 'normal'};`;

        var cols = [{
            key: '__pk__',
            label: pk,
            headAlign: pkGridState.headAlign,
            bodyAlign: pkGridState.bodyAlign,
            isEditLink: pkGridState.isEditLink,
            sample: '1'
        }];

        $('#fieldsTable tbody tr').each(function (idx) {
            var $r = $(this);
            if (!$r.find('.f-grid').is(':checked')) return;
            var lbl = $r.find('.f-lbl').val().trim() || $r.find('.f-col').val().trim();
            var it = $r.find('.f-input').val();
            cols.push({
                key: 'f-' + idx,
                rowIndex: idx,
                label: lbl,
                headAlign: $r.find('.f-head-align').val() || headAlign,
                bodyAlign: $r.find('.f-body-align').val() || bodyAlign,
                isEditLink: $r.find('.f-editlink').is(':checked'),
                sample: it === 'Date' ? '2026-12-24' : (it === 'Number' ? '10' : (it === 'Checkbox' ? 'Yes' : 'Sample ' + lbl))
            });
        });

        $('#joinsTable tbody tr').each(function () {
            var $r = $(this);
            if (!$r.find('.j-grid').is(':checked')) return;
            getJoinOutputColumnsForRow($r).forEach(function (o) {
                cols.push({
                    key: 'j-' + o.alias,
                    label: o.alias,
                    headAlign: headAlign,
                    bodyAlign: bodyAlign,
                    isEditLink: false,
                    sample: 'Joined ' + o.alias
                });
            });
        });

        $('#computedColsTable tbody tr').each(function () {
            var $c = $(this);
            if (!$c.find('.c-grid').is(':checked')) return;
            var nm = $c.find('.c-name').val().trim();
            var lbl = $c.find('.c-lbl').val().trim() || nm;
            var dt = $c.find('.c-type').val() || 'nvarchar(250)';
            if (nm) {
                cols.push({
                    key: 'c-' + nm,
                    label: lbl,
                    headAlign: $c.find('.c-head-align').val() || headAlign,
                    bodyAlign: $c.find('.c-body-align').val() || bodyAlign,
                    isEditLink: false,
                    sample: dt === 'nvarchar(250)' ? ('Combined ' + lbl) : '100.00'
                });
            }
        });

        var $thead = $('#visualGridPreviewTable thead').empty();
        var $tbody = $('#visualGridPreviewTable tbody').empty();

        var thHtml = cols.map(function (c) {
            var cls = alignToClass(c.headAlign);
            var canEditCol = c.key === '__pk__' || c.rowIndex !== undefined;
            var controls = canEditCol
                ? `<div class="mt-1 d-inline-flex gap-1 ms-1" style="font-weight:normal; font-style:normal;">
                    <span class="small text-muted" style="font-size:.65rem;">H:</span>
                    <button type="button" class="btn btn-xs py-0 px-1 border js-col-head-align ${c.headAlign === 'left' ? 'btn-primary' : 'btn-light'}" data-key="${c.key}" data-align="left" title="Header Align Left">L</button>
                    <button type="button" class="btn btn-xs py-0 px-1 border js-col-head-align ${c.headAlign === 'center' ? 'btn-primary' : 'btn-light'}" data-key="${c.key}" data-align="center" title="Header Align Center">C</button>
                    <button type="button" class="btn btn-xs py-0 px-1 border js-col-head-align ${c.headAlign === 'right' ? 'btn-primary' : 'btn-light'}" data-key="${c.key}" data-align="right" title="Header Align Right">R</button>
                    <button type="button" class="btn btn-xs py-0 px-1 border js-col-link ${c.isEditLink ? 'btn-info text-white' : 'btn-light'}" data-key="${c.key}" title="Toggle Edit Link"><i class="fas fa-link"></i></button>
                   </div>`
                : '';
            return `<th class="${cls}" style="${thStyle}">${c.label}${controls}</th>`;
        }).join('');

        var tdHtml = cols.map(function (c) {
            var cls = alignToClass(c.bodyAlign);
            var content = c.isEditLink
                ? `<a href="javascript:void(0)" class="text-primary fw-semibold js-preview-edit-link" title="Click populates Edit Form">${c.sample}</a>`
                : c.sample;
            var canEditCol = c.key === '__pk__' || c.rowIndex !== undefined;
            var bodyControls = canEditCol
                ? `<div class="mt-1 d-inline-flex gap-1 ms-1">
                    <span class="small text-muted" style="font-size:.65rem;">B:</span>
                    <button type="button" class="btn btn-xs py-0 px-1 border js-col-body-align ${c.bodyAlign === 'left' ? 'btn-success text-white' : 'btn-light'}" data-key="${c.key}" data-align="left" title="Body Align Left">L</button>
                    <button type="button" class="btn btn-xs py-0 px-1 border js-col-body-align ${c.bodyAlign === 'center' ? 'btn-success text-white' : 'btn-light'}" data-key="${c.key}" data-align="center" title="Body Align Center">C</button>
                    <button type="button" class="btn btn-xs py-0 px-1 border js-col-body-align ${c.bodyAlign === 'right' ? 'btn-success text-white' : 'btn-light'}" data-key="${c.key}" data-align="right" title="Body Align Right">R</button>
                   </div>`
                : '';
            return `<td class="small ${cls}">${content}${bodyControls}</td>`;
        }).join('');

        $thead.append('<tr>' + thHtml + '</tr>');
        $tbody.append('<tr>' + tdHtml + '</tr>');
    }

    $(document).on('click', '.js-col-head-align', function () {
        var key = $(this).data('key');
        var align = $(this).data('align');
        if (key === '__pk__') {
            pkGridState.headAlign = align;
        } else if (String(key).indexOf('f-') === 0) {
            var idx = parseInt(String(key).substring(2), 10);
            $('#fieldsTable tbody tr').eq(idx).find('.f-head-align').val(align);
        }
        renderVisualGridPreview();
    });

    $(document).on('click', '.js-col-body-align', function () {
        var key = $(this).data('key');
        var align = $(this).data('align');
        if (key === '__pk__') {
            pkGridState.bodyAlign = align;
        } else if (String(key).indexOf('f-') === 0) {
            var idx = parseInt(String(key).substring(2), 10);
            $('#fieldsTable tbody tr').eq(idx).find('.f-body-align').val(align);
        }
        renderVisualGridPreview();
    });

    $(document).on('click', '.js-col-link', function () {
        var key = $(this).data('key');
        if (key === '__pk__') {
            pkGridState.isEditLink = !pkGridState.isEditLink;
        } else if (String(key).indexOf('f-') === 0) {
            var idx = parseInt(String(key).substring(2), 10);
            var $chk = $('#fieldsTable tbody tr').eq(idx).find('.f-editlink');
            $chk.prop('checked', !$chk.is(':checked'));
        }
        renderVisualGridPreview();
    });

    $(document).on('click', '.js-preview-edit-link', function () {
        toastr.info('Runtime-এ এই লিংকে ক্লিক করলে /GetById থেকে ডেটা এনে বাম/উপরের Setup ফর্মে অটো-পপুলেট হবে।');
    });

    $(document).on('change', '#GridHeaderBgType', function () {
        if ($(this).val() === 'Gradient') $('#GridHeaderGradientEnd').show();
        else $('#GridHeaderGradientEnd').hide();
        renderVisualGridPreview();
    });

    $(document).on('change', '#GridHeaderAlign', function () {
        var val = $(this).val();
        pkGridState.headAlign = val;
        $('#fieldsTable tbody tr .f-head-align').val(val);
        renderVisualGridPreview();
    });

    $(document).on('change', '#GridBodyAlign', function () {
        var val = $(this).val();
        pkGridState.bodyAlign = val;
        $('#fieldsTable tbody tr .f-body-align').val(val);
        renderVisualGridPreview();
    });

    $(document).on('change input', '#GridPosition, #GridHeaderBold, #GridHeaderItalic, #GridHeaderTextColor, #GridHeaderBgColor, #GridHeaderGradientEnd', function () {
        renderVisualGridPreview();
    });

    // Mouse drag resize handler for Width (col-md-1..12) and Height (px)
    var dragState = null;
    $(document).on('mousedown', '.pb-resize-right, .pb-resize-bottom, .pb-resize-corner', function (e) {
        e.preventDefault();
        var $handle = $(this);
        var $col = $handle.closest('.pb-field-col');
        var $card = $col.find('.pb-field-card');
        var rowIndex = parseInt($col.attr('data-row-index'), 10);
        var $tr = $('#fieldsTable tbody tr').eq(rowIndex);
        var canvasWidth = $('#visualFormRow').width() || 1000;

        dragState = {
            mode: $handle.hasClass('pb-resize-right') ? 'x' : ($handle.hasClass('pb-resize-bottom') ? 'y' : 'xy'),
            startX: e.clientX,
            startY: e.clientY,
            startColW: parseInt($tr.find('.f-colw').val() || 6, 10),
            startHeight: parseInt($tr.find('.f-height').val() || 36, 10),
            canvasWidth: canvasWidth,
            $col: $col,
            $card: $card,
            $tr: $tr
        };
        $card.addClass('is-resizing');
    });

    $(document).on('mousemove', function (e) {
        if (!dragState) return;
        var dx = e.clientX - dragState.startX;
        var dy = e.clientY - dragState.startY;
        var newColW = dragState.startColW;
        var newH = dragState.startHeight;

        if (dragState.mode === 'x' || dragState.mode === 'xy') {
            var colUnitPx = dragState.canvasWidth / 12;
            var deltaCols = Math.round(dx / colUnitPx);
            newColW = Math.min(12, Math.max(1, dragState.startColW + deltaCols));
            dragState.$col.removeClass(function (_, cls) {
                return (cls.match(/\bcol-md-\d+/g) || []).join(' ');
            }).addClass('col-md-' + newColW);
            dragState.$tr.find('.f-colw').val(newColW);
        }

        if (dragState.mode === 'y' || dragState.mode === 'xy') {
            newH = Math.min(300, Math.max(28, dragState.startHeight + Math.round(dy)));
            dragState.$card.find('input.form-control, select.form-select, textarea.form-control').css('height', newH + 'px');
            dragState.$card.find('.input-group').css('height', newH + 'px');
            dragState.$tr.find('.f-height').val(newH);
        }

        dragState.$card.find('.js-dim-label').text('col-' + newColW + ' | ' + newH + 'px');
    });

    $(document).on('mouseup', function () {
        if (dragState) {
            dragState.$card.removeClass('is-resizing');
            dragState = null;
        }
    });

    // Live sync when editing fields
    $(document).on('change keyup', '#fieldsTable input, #fieldsTable select', function () {
        var $tr = $(this).closest('tr');
        if ($(this).hasClass('f-input')) {
            var val = $(this).val();
            if (val === 'SingleDropdown' || val === 'MultiDropdown') {
                $tr.find('.f-plus').prop('checked', true);
            }
            if (val === 'TextArea' && parseInt($tr.find('.f-height').val(), 10) < 70) {
                $tr.find('.f-height').val(84);
                $tr.find('.f-colw').val(12);
            }
        }
        refreshAllJoinSourceColumns();
        renderVisualDesigner();
    });

    $(document).on('change keyup', '#QueryMode, #LinkedSpName, #PrimaryKeyColumn', function () {
        refreshAllJoinSourceColumns();
        renderVisualGridPreview();
    });

    // Initial sample fields
    addFieldRow({ columnName: 'BrandName', label: 'Brand Name', sqlType: 'nvarchar(150)', inputType: 'Text', colWidth: 6, heightPx: 36, isRequired: true, showInGrid: true, isSearchable: true });
    addFieldRow({ columnName: 'CompanyCode', label: 'Company', sqlType: 'nvarchar(50)', inputType: 'SingleDropdown', colWidth: 6, heightPx: 36, lookupUrl: '/Lookup/Companies', quickAddUrl: '/Companies', showQuickAddPlus: true, isRequired: false, showInGrid: true, isSearchable: false });

    $('#btnAddField').on('click', function () { addFieldRow(); });
    $('#btnAlterTableInDb').on('click', function () {
        var payload = collectPayload(true, false);
        if (!payload.tableName) {
            toastr.warning('Please select or enter a SQL Table Name first.');
            return;
        }
        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/PageBuilder/AlterTable',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: JSON.stringify(payload),
            success: function (res) {
                if (res.success) {
                    toastr.success(res.message);
                    if (res.alterSql) {
                        $('#outSql').text(res.alterSql);
                        $('#outputCard').show();
                    }
                } else {
                    toastr.error(res.message || 'Alter Table failed.');
                }
            },
            error: function (xhr) {
                toastr.error('Alter Table failed: ' + xhr.status);
            }
        });
    });
    $('#btnAddJoin').on('click', function () { addJoinRow(); });
    $('#btnRefreshCanvas').on('click', function () { renderVisualDesigner(); });
    $(document).on('click', '.js-remove-row', function () {
        $(this).closest('tr').remove();
        refreshAllJoinSourceColumns();
        renderVisualDesigner();
    });

    // Auto-Create SP & Indexes button
    $('#btnCreateSpAndIndexes').on('click', function () {
        var payload = collectPayload(true, false);
        if (!payload.tableName || !payload.moduleName) {
            toastr.warning('Table Name and Module Name are required.');
            return;
        }
        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/PageBuilder/CreateSpAndIndexes',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: JSON.stringify(payload),
            success: function (res) {
                if (!res.success) {
                    toastr.error(res.message || 'Failed to create SP & Indexes.');
                    return;
                }
                toastr.success(res.message);
                $('#LinkedSpName').val(res.spName);
                $('#SpCustomName').val(res.spName);
                $('#spSqlEditor').val(res.spSql);
                $('#spSqlEditorWrap').show();
                loadSpParamsAndSql(res.spName);
                renderVisualGridPreview();
            },
            error: function (xhr) {
                toastr.error('Request failed: ' + xhr.status);
            }
        });
    });

    // Toggle Existing DB Table vs New Table Name
    $('#btnToggleNewTable').on('click', function () {
        isNewTableMode = !isNewTableMode;
        if (isNewTableMode) {
            $('#existingTableSelectWrap').hide();
            $('#newTableInputWrap').show();
            $(this).html('<i class="fas fa-database"></i> Existing Table');
        } else {
            $('#newTableInputWrap').hide();
            $('#existingTableSelectWrap').show();
            $(this).html('<i class="fas fa-plus-circle"></i> New Table');
        }
    });

    var latestTableReq = 0;

    function loadDesignOrSchemaForTable(tableName) {
        if (!tableName) return;
        var reqId = ++latestTableReq;
        $('#LinkedSpName').val('');
        $('#SpCustomName').val('');
        $('#spParamsContainer').empty();
        $('#spSqlEditor').val('');
        $('#spSqlEditorWrap').hide();

        $.get('/PageBuilder/GetTableDesign', { tableName: tableName }, function (res) {
            if (reqId !== latestTableReq) return;
            if (res && res.hasSavedDesign && res.design) {
                var d = res.design;
                $('#ModuleName').val(d.moduleName || toModuleName(tableName));
                $('#PageTitle').val(d.pageTitle || toTitle(d.moduleName));
                $('#MenuTitle').val(d.menuTitle || d.pageTitle);
                $('#MenuIcon').val(d.menuIcon || 'fas fa-tags');
                $('#MenuParentId').val(d.menuParentId || '0').trigger('change');
                $('#PrimaryKeyColumn').val(d.primaryKeyColumn || 'AutoId');
                $('#QueryMode').val(d.queryMode || 'SP');
                $('#LinkedSpName').val(d.storedProcedureName || '');
                $('#CreateMenu').prop('checked', d.createMenu !== false);
                $('#GridPosition').val(d.gridPosition || 'Right');
                $('#GridHeaderAlign').val(d.gridHeaderAlign || 'left');
                $('#GridBodyAlign').val(d.gridBodyAlign || 'left');
                $('#GridHeaderBold').prop('checked', d.gridHeaderBold !== false);
                $('#GridHeaderItalic').prop('checked', !!d.gridHeaderItalic);
                $('#GridHeaderTextColor').val(d.gridHeaderTextColor || '#0f172a');
                $('#GridHeaderBgType').val(d.gridHeaderBgType || 'Solid').trigger('change');
                $('#GridHeaderBgColor').val(d.gridHeaderBgColor || '#f8fafc');
                $('#GridHeaderGradientEnd').val(d.gridHeaderGradientEnd || '#dbeafe');
                pkGridState.headAlign = d.pkHeadAlign || 'center';
                pkGridState.bodyAlign = d.pkBodyAlign || 'center';
                pkGridState.isEditLink = d.pkIsEditLink !== false;

                $('#fieldsTable tbody').empty();
                (d.fields || []).forEach(function (f) { addFieldRow(f); });
                $('#joinsTable tbody').empty();
                (d.joins || []).forEach(function (j) { addJoinRow(j); });
                $('#computedColsTable tbody').empty();
                (d.computedColumns || []).forEach(function (c) { addComputedColRow(c); });
                initSharedDropdownsIn($('#QueryMode, #GridPosition, #GridHeaderAlign, #GridBodyAlign, #GridHeaderBgType, #MenuParentId').parent(), true);
                refreshAllJoinSourceColumns();
                refreshCalcColumnPickers();

                if (d.storedProcedureName) {
                    $('#SpCustomName').val(d.storedProcedureName);
                    loadSpParamsAndSql(d.storedProcedureName);
                }
                toastr.success('Loaded saved design for ' + tableName + '.');
                return;
            }

            if (!res || !res.fields || res.fields.length === 0) {
                toastr.info('Table not found in DB yet (new table will be created on Publish).');
                return;
            }

            var mod = toModuleName(tableName);
            $('#ModuleName').val(mod);
            $('#PageTitle').val(toTitle(mod) + ' Setup');
            $('#MenuTitle').val(toTitle(mod) + ' Setup');
            $('#PrimaryKeyColumn').val(res.primaryKey || 'AutoId');
            $('#fieldsTable tbody').empty();
            res.fields.forEach(function (f) { addFieldRow(f); });
            $('#joinsTable tbody').empty();
            $('#computedColsTable tbody').empty();
            refreshAllJoinSourceColumns();
            refreshCalcColumnPickers();

            if (res.detectedSp) {
                $('#LinkedSpName').val(res.detectedSp);
                $('#SpCustomName').val(res.detectedSp);
                loadSpParamsAndSql(res.detectedSp);
                toastr.success('Loaded ' + res.fields.length + ' columns & linked SP (' + res.detectedSp + ').');
            } else {
                $('#LinkedSpName').val('');
                toastr.success('Loaded ' + res.fields.length + ' columns from ' + tableName + ' (PK: ' + res.primaryKey + ').');
            }
            renderVisualGridPreview();
        });
    }

    $(document).on('change', '#TableNameSelect', function () {
        var val = $(this).val();
        var $opt = $(this).find('option:selected');
        var hasScreen = $opt.attr('data-has-screen') === 'true';
        var screenName = $opt.attr('data-screen') || '';

        if (!val) {
            $('#tableScreenStatusBadge').empty();
            return;
        }
        $('#TableName').val(val);
        if (hasScreen) {
            $('#tableScreenStatusBadge').html('<span class="badge bg-success"><i class="fas fa-check-circle me-1"></i>Screen Exists: ' + screenName + '</span>');
        } else {
            $('#tableScreenStatusBadge').html('<span class="badge bg-warning text-dark"><i class="fas fa-exclamation-circle me-1"></i>No Screen Yet (Ready to Design)</span>');
        }
        loadDesignOrSchemaForTable(val);
    });

    $('#btnLoadTableSchema').on('click', function () {
        var tableName = $('#TableName').val().trim();
        if (!tableName) {
            toastr.warning('Please enter or select an existing SQL Table Name.');
            return;
        }
        loadDesignOrSchemaForTable(tableName);
    });

    // Stored Procedure Runner & SQL Editor
    function getSelectedSpName() {
        var custom = $('#SpCustomName').val().trim();
        return custom || $('#SpSelect').val();
    }

    function loadSpParamsAndSql(spName) {
        if (!spName) {
            $('#spParamsContainer').empty();
            $('#spSqlEditorWrap').hide();
            return;
        }
        $.get('/PageBuilder/GetStoredProcedureParameters', { spName: spName }, function (params) {
            var $c = $('#spParamsContainer');
            $c.empty();
            if (!params || params.length === 0) {
                $c.html('<div class="col-12 small text-muted">No input parameters required for ' + spName + '.</div>');
            } else {
                params.forEach(function (p) {
                    var isDate = /date/i.test(p.dataType || '');
                    var defVal = '';
                    if (/^@?PageNumber$/i.test(p.name)) defVal = '1';
                    else if (/^@?PageSize$/i.test(p.name)) defVal = '10';
                    else if (/^@?SortDirection$/i.test(p.name)) defVal = 'DESC';
                    $c.append(`
                        <div class="col-md-3">
                            <label class="form-label small fw-semibold mb-1">${p.name} <span class="text-muted">(${p.dataType})</span></label>
                            <input type="text" class="form-control form-control-sm sp-param-input ${isDate ? 'custom-datepicker' : ''}" data-param="${p.name}" data-type="${p.dataType}" value="${defVal}" placeholder="${isDate ? 'YYYY-MM-DD' : 'NULL (optional)'}" />
                        </div>
                    `);
                });
                initSharedDatePickersIn($c);
            }
        });

        $.get('/PageBuilder/GetStoredProcedureDefinition', { spName: spName }, function (res) {
            if (res && res.definition) {
                var def = res.definition.replace(/^\s*CREATE\s+PROCEDURE/i, 'CREATE OR ALTER PROCEDURE');
                $('#spSqlEditor').val(def);
                $('#spSqlEditorWrap').show();
            } else {
                $('#spSqlEditor').val('');
                $('#spSqlEditorWrap').hide();
            }
        });
    }

    $('#SpSelect').on('change', function () {
        var sp = $(this).val();
        $('#SpCustomName').val(sp);
        if (sp && !$('#LinkedSpName').val().trim()) {
            $('#LinkedSpName').val(sp);
        }
        loadSpParamsAndSql(sp);
    });

    $('#btnLoadSpParams').on('click', function () {
        loadSpParamsAndSql(getSelectedSpName());
    });

    $('#btnUpdateSpInDb').on('click', function () {
        var sqlDef = $('#spSqlEditor').val();
        if (!sqlDef || !sqlDef.trim()) {
            toastr.warning('Load or enter Stored Procedure SQL first.');
            return;
        }
        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/PageBuilder/UpdateStoredProcedure',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: JSON.stringify({ procedureName: getSelectedSpName(), sqlDefinition: sqlDef }),
            success: function (res) {
                if (res.success) {
                    toastr.success(res.message);
                } else {
                    toastr.error(res.message);
                }
            },
            error: function (xhr) {
                toastr.error('SP update failed: ' + xhr.status);
            }
        });
    });

    $('#btnExecuteSp').on('click', function () {
        var spName = getSelectedSpName();
        if (!spName) {
            toastr.warning('Please select or enter a Stored Procedure name.');
            return;
        }
        var params = [];
        $('.sp-param-input').each(function () {
            params.push({
                name: $(this).data('param'),
                dataType: $(this).data('type'),
                value: $(this).val()
            });
        });

        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/PageBuilder/ExecuteStoredProcedure',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: JSON.stringify({ procedureName: spName, parameters: params }),
            success: function (res) {
                if (!res.success) {
                    $('#spExecuteStatus').html('<span class="text-danger fw-semibold"><i class="fas fa-times-circle me-1"></i>' + (res.message || 'Execution failed') + '</span>');
                    $('#spResultWrap').hide();
                    return;
                }
                $('#spExecuteStatus').html('<span class="text-success fw-semibold"><i class="fas fa-check-circle me-1"></i>' + res.message + '</span>');
                var $thead = $('#spResultTable thead').empty();
                var $tbody = $('#spResultTable tbody').empty();
                if (res.columns && res.columns.length > 0) {
                    var hr = '<tr>' + res.columns.map(function (c) { return '<th>' + c + '</th>'; }).join('') + '</tr>';
                    $thead.append(hr);
                    (res.rows || []).forEach(function (r) {
                        var tr = '<tr>' + res.columns.map(function (c) {
                            var v = r[c];
                            return '<td>' + (v === null || v === undefined ? '<span class="text-muted">NULL</span>' : String(v)) + '</td>';
                        }).join('') + '</tr>';
                        $tbody.append(tr);
                    });
                    $('#spResultWrap').show();
                } else {
                    $('#spResultWrap').hide();
                }
            },
            error: function (xhr) {
                toastr.error('SP execution failed: ' + xhr.status);
            }
        });
    });

    function collectPayload(executeSql, writeFiles) {
        var fields = [];
        $('#fieldsTable tbody tr').each(function (idx) {
            var $r = $(this);
            var col = $r.find('.f-col').val().trim();
            if (!col) return;
            fields.push({
                columnName: col,
                label: $r.find('.f-lbl').val().trim() || col,
                sqlType: $r.find('.f-sql').val(),
                inputType: $r.find('.f-input').val(),
                colWidth: parseInt($r.find('.f-colw').val() || 6, 10),
                heightPx: parseInt($r.find('.f-height').val() || 36, 10),
                sortOrder: idx + 1,
                lookupUrl: $r.find('.f-lookup').val().trim(),
                quickAddUrl: $r.find('.f-quick').val().trim(),
                showQuickAddPlus: $r.find('.f-plus').is(':checked'),
                isReadOnly: $r.find('.f-readonly').is(':checked'),
                isHidden: $r.find('.f-hidden').is(':checked'),
                isRequired: $r.find('.f-req').is(':checked'),
                showInGrid: $r.find('.f-grid').is(':checked'),
                gridHeadAlign: $r.find('.f-head-align').val() || 'left',
                gridBodyAlign: $r.find('.f-body-align').val() || 'left',
                isEditLink: $r.find('.f-editlink').is(':checked'),
                isSearchable: $r.find('.f-search').is(':checked'),
                isSortable: true
            });
        });

        var joins = [];
        $('#joinsTable tbody tr').each(function () {
            var $r = $(this);
            var jt = $r.find('.j-table').val();
            if (!jt) return;
            var selCols = getJoinSelectedColsArray($r);
            joins.push({
                joinType: $r.find('.j-type').val(),
                sourceAlias: $r.find('.j-src').val() || 't',
                joinTable: jt,
                alias: $r.find('.j-alias').val().trim() || 'j1',
                localColumn: $r.find('.j-local').val() || '',
                foreignColumn: $r.find('.j-foreign').val() || '',
                selectColumn: selCols[0] || '',
                selectAlias: $r.find('.j-selalias').val().trim() || selCols[0] || '',
                selectColumns: selCols,
                showInGrid: $r.find('.j-grid').is(':checked')
            });
        });

        var computedColumns = [];
        $('#computedColsTable tbody tr').each(function () {
            var $c = $(this);
            var nm = $c.find('.c-name').val().trim();
            if (!nm) return;
            computedColumns.push({
                columnName: nm,
                label: $c.find('.c-lbl').val().trim() || nm,
                dataType: $c.find('.c-type').val() || 'nvarchar(250)',
                sqlExpression: $c.find('.c-sql').val().trim(),
                linqExpression: $c.find('.c-linq').val().trim(),
                showInGrid: $c.find('.c-grid').is(':checked'),
                gridHeadAlign: $c.find('.c-head-align').val() || 'left',
                gridBodyAlign: $c.find('.c-body-align').val() || 'left'
            });
        });

        var tableName = isNewTableMode
            ? $('#TableName').val().trim()
            : ($('#TableNameSelect').val() || $('#TableName').val().trim());

        return {
            moduleName: $('#ModuleName').val().trim(),
            pageTitle: $('#PageTitle').val().trim(),
            tableName: tableName,
            primaryKeyColumn: $('#PrimaryKeyColumn').val().trim() || 'AutoId',
            menuParentId: $('#MenuParentId').val(),
            menuTitle: $('#MenuTitle').val().trim(),
            menuIcon: $('#MenuIcon').val().trim(),
            createMenu: $('#CreateMenu').is(':checked'),
            allowAlterExistingTable: $('#AllowAlterExistingTable').is(':checked'),
            queryMode: $('#QueryMode').val() || 'SP',
            storedProcedureName: $('#LinkedSpName').val().trim(),
            gridPosition: $('#GridPosition').val() || 'Right',
            pkIsEditLink: pkGridState.isEditLink,
            pkHeadAlign: pkGridState.headAlign,
            pkBodyAlign: pkGridState.bodyAlign,
            gridHeaderAlign: $('#GridHeaderAlign').val() || 'left',
            gridBodyAlign: $('#GridBodyAlign').val() || 'left',
            gridHeaderBold: $('#GridHeaderBold').is(':checked'),
            gridHeaderItalic: $('#GridHeaderItalic').is(':checked'),
            gridHeaderTextColor: $('#GridHeaderTextColor').val() || '#0f172a',
            gridHeaderBgType: $('#GridHeaderBgType').val() || 'Solid',
            gridHeaderBgColor: $('#GridHeaderBgColor').val() || '#f8fafc',
            gridHeaderGradientEnd: $('#GridHeaderGradientEnd').val() || '#dbeafe',
            executeSqlOnDb: executeSql,
            writeFilesToProject: writeFiles,
            fields: fields,
            joins: joins,
            computedColumns: computedColumns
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
                if (writeFiles && payload.moduleName) {
                    var url = '/' + payload.moduleName;
                    $('#lnkOpenLivePage').attr('href', url).html('<i class="fas fa-rocket me-1"></i> Open /' + payload.moduleName).show();
                    toastr.info('নতুন Controller তৈরি হলে Visual Studio থেকে অ্যাপটি এক বার Restart (Ctrl+F5) করে /' + payload.moduleName + ' ওপেন করুন।');
                }
            },
            error: function (xhr) {
                toastr.error('Request failed: ' + xhr.status);
            }
        });
    }

    $('#btnSaveDesignDraft').on('click', function () {
        var payload = collectPayload(false, false);
        if (!payload.tableName) {
            toastr.warning('Please select or enter a SQL Table Name first.');
            return;
        }
        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/PageBuilder/SaveDesign',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: JSON.stringify(payload),
            success: function (res) {
                if (res.success) toastr.success(res.message);
                else toastr.error(res.message || 'Failed to save design.');
            }
        });
    });

    $('#btnPreviewNewTab').on('click', function () {
        var payload = collectPayload(false, false);
        var title = payload.pageTitle || payload.moduleName || 'Page Preview';
        var setupHtml = $('#visualFormRow').clone();
        setupHtml.find('.pb-resize-right, .pb-resize-bottom, .pb-resize-corner, .pb-dim-badge').remove();
        setupHtml.find('.pb-field-card').css({ border: 'none', padding: '0', boxShadow: 'none' });
        setupHtml.find('input, select, textarea').prop('disabled', false).prop('readonly', false);

        var gridHtml = $('#visualGridPreviewTable').clone();
        gridHtml.find('.js-col-head-align, .js-col-body-align, .js-col-link, span.small.text-muted').remove();

        var isBottom = payload.gridPosition === 'Bottom';
        var setupCol = isBottom ? 'col-12 mb-3' : 'col-lg-5';
        var gridCol = isBottom ? 'col-12' : 'col-lg-7';

        var win = window.open('', '_blank');
        if (!win) {
            toastr.warning('Popup blocked! Please allow popups for this site.');
            return;
        }
        win.document.open();
        win.document.write(`<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8" />
    <title>${title} - Preview</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
</head>
<body class="bg-light p-3">
    <div class="container-fluid">
        <div class="alert alert-info py-2 small d-flex justify-content-between align-items-center">
            <span><strong>UI Preview (${title})</strong> — লাইভ পেজ (/${payload.moduleName || 'Module'}) দেখতে Update &amp; Publish করার পর অ্যাপ Restart করে ওপেন করুন।</span>
            <button onclick="window.close()" class="btn btn-sm btn-outline-secondary">Close</button>
        </div>
        <div class="card shadow-sm mb-3">
            <div class="card-header bg-white d-flex justify-content-between align-items-center">
                <h6 class="mb-0 fw-bold">${title}</h6>
                <div class="d-flex gap-2">
                    <button class="btn btn-sm btn-success"><i class="fas fa-save me-1"></i>Save</button>
                    <button class="btn btn-sm btn-secondary"><i class="fas fa-eraser me-1"></i>Clear</button>
                    <button class="btn btn-sm btn-danger"><i class="fas fa-trash me-1"></i>Delete</button>
                </div>
            </div>
        </div>
        <div class="row g-3">
            <div class="${setupCol}">
                <div class="card shadow-sm p-3 bg-white">
                    <div class="row g-2">${setupHtml.html()}</div>
                </div>
            </div>
            <div class="${gridCol}">
                <div class="card shadow-sm p-3 bg-white">
                    <div class="table-responsive">${gridHtml.prop('outerHTML')}</div>
                </div>
            </div>
        </div>
    </div>
</body>
</html>`);
        win.document.close();
    });

    $('#btnPreviewGenerate').on('click', function () { runGenerate(false, false); });
    $('#btnGenerateAndApply, .js-pagebuilder-save').on('click', function () { runGenerate(true, true); });
    $('.js-pagebuilder-clear').on('click', function () {
        $('#TableNameSelect').val('').trigger('change');
        $('#ModuleName').val('');
        $('#PageTitle').val('');
        $('#MenuTitle').val('');
        $('#PrimaryKeyColumn').val('AutoId');
        $('#fieldsTable tbody').empty();
        $('#joinsTable tbody').empty();
        $('#outputCard').hide();
        renderVisualDesigner();
        toastr.info('Page Builder form cleared.');
    });
});
