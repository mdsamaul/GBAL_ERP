$(function () {
    var grid = $.baseGrid.init({
        gridSelector: '#brand-grid',
        ajaxUrl: '/Brand/GetPaginatedData',
        ajaxType: 'POST',
        serverSide: true,
        pageLength: 10,
        order: [[0, 'desc']],
        columns: [{ data: 'autoId' }, { data: 'brandName' }, { data: 'companyCode' }]
    });

    $(document).on('click', '.js-brand-save', function () {
        $.post('/Brand/Save', $('#brand-form').serialize(), function (res) {
            if (res.isSuccess) {
                toastr.success(res.message);
                $('#brand-form')[0].reset();
                if (grid) grid.ajax.reload(null, false);
            } else {
                toastr.error(res.message);
            }
        });
    });

    $(document).on('click', '.js-brand-clear', function () {
        $('#brand-form')[0].reset();
    });
});
