$(function () {
    if ($.gctlGrid && typeof $.gctlGrid.initFromModel === 'function') {
        $.gctlGrid.initFromModel({ gridId: 'brand-grid' });
    }

    function reloadGrid() {
        var dt = ($.gctlGrid && typeof $.gctlGrid.getTable === 'function') ? $.gctlGrid.getTable('brand-grid') : null;
        if (dt) dt.ajax.reload(null, false);
    }

    $(document).on('click', '.js-brand-edit', function () {
        var id = $(this).data('id');
        if (!id) return;
        $.get('/Brand/GetById', { id: id }, function (item) {
            if (!item) return;
            $('#PrimaryKeyValue').val(item.primaryKeyValue ?? item.autoId ?? id);
                $('#BrandName').val(item.brandName ?? '');
                $('#CompanyCode').val(item.companyCode).trigger('change');
        });
    });

    $(document).on('click', '.js-brand-save', function () {
        $.post('/Brand/Save', $('#brand-form').serialize(), function (res) {
            if (res.isSuccess) {
                toastr.success(res.message);
                $('#brand-form')[0].reset();
                $('#PrimaryKeyValue').val('');
                reloadGrid();
            } else {
                toastr.error(res.message);
            }
        });
    });

    $(document).on('click', '.js-brand-clear', function () {
        $('#brand-form')[0].reset();
        $('#PrimaryKeyValue').val('');
    });

    $(document).on('click', '.js-brand-delete', function () {
        var ids = [];
        $('.brand-checkbox:checked').each(function () {
            var v = $(this).val();
            if (v) ids.push(String(v));
        });
        if (ids.length === 0) {
            toastr.warning('Please select at least one record to delete.');
            return;
        }
        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/Brand/Delete',
            type: 'POST',
            contentType: 'application/json',
            headers: token ? { 'RequestVerificationToken': token } : {},
            data: JSON.stringify(ids),
            success: function (res) {
                if (res.isSuccess) {
                    toastr.success(res.message);
                    reloadGrid();
                } else {
                    toastr.error(res.message);
                }
            }
        });
    });
});
