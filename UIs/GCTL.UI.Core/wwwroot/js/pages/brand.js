$(function () {
    if ($.gctlGrid && typeof $.gctlGrid.initFromModel === 'function') {
        $.gctlGrid.initFromModel({ gridId: 'brand-grid' });
    }

    function reloadGrid() {
        var dt = ($.gctlGrid && typeof $.gctlGrid.getTable === 'function') ? $.gctlGrid.getTable('brand-grid') : null;
        if (dt) dt.ajax.reload(null, false);
    }

    $(document).on('click', '.js-brand-save', function () {
        $.post('/Brand/Save', $('#brand-form').serialize(), function (res) {
            if (res.isSuccess) {
                toastr.success(res.message);
                $('#brand-form')[0].reset();
                reloadGrid();
            } else {
                toastr.error(res.message);
            }
        });
    });

    $(document).on('click', '.js-brand-clear', function () {
        $('#brand-form')[0].reset();
    });
});
