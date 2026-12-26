$(function () {
    if ($.gctlGrid && typeof $.gctlGrid.initFromModel === 'function') {
        $.gctlGrid.initFromModel({ gridId: 'bloodGroup-grid' });
    }

    function reloadGrid() {
        var dt = ($.gctlGrid && typeof $.gctlGrid.getTable === 'function') ? $.gctlGrid.getTable('bloodGroup-grid') : null;
        if (dt) dt.ajax.reload(null, false);
    }

    $(document).on('click', '.js-bloodGroup-edit', function () {
        var id = $(this).data('id');
        if (!id) return;
        $.get('/BloodGroup/GetById', { id: id }, function (item) {
            if (!item) return;
            $('#PrimaryKeyValue').val(item.primaryKeyValue ?? item.bloodGroupCode ?? id);
                $('#autoId').val(item.autoId ?? '');
                $('#BloodGroup').val(item.bloodGroup ?? '');
                $('#banglaBloodGroup').val(item.banglaBloodGroup ?? '');
        });
    });

    $(document).on('click', '.js-bloodGroup-save', function () {
        $.post('/BloodGroup/Save', $('#bloodGroup-form').serialize(), function (res) {
            if (res.isSuccess) {
                toastr.success(res.message);
                $('#bloodGroup-form')[0].reset();
                $('#PrimaryKeyValue').val('');
                reloadGrid();
            } else {
                toastr.error(res.message);
            }
        });
    });

    $(document).on('click', '.js-bloodGroup-clear', function () {
        $('#bloodGroup-form')[0].reset();
        $('#PrimaryKeyValue').val('');
    });

    $(document).on('click', '.js-bloodGroup-delete', function () {
        var ids = [];
        $('.bloodGroup-checkbox:checked').each(function () {
            var v = $(this).val();
            if (v) ids.push(String(v));
        });
        if (ids.length === 0) {
            toastr.warning('Please select at least one record to delete.');
            return;
        }
        var token = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/BloodGroup/Delete',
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
