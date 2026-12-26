$(function () {
    var grid = $.baseGrid.init({
        gridSelector: '#brand-grid',
        ajaxUrl: '/Brand/GetPaginatedData',
        ajaxType: 'POST',
        serverSide: true,
        pageLength: 10,
        order: [[0, 'desc']],
        columns: [{ data: 'autoId', createdCell: function (td) { $(td).addClass('text-center'); }, render: function (data, type, row) { var idVal = row.autoId ?? row.id ?? data; return '<a href="javascript:void(0)" class="js-brand-edit text-primary fw-semibold" data-id="' + idVal + '">' + (data ?? '') + '</a>'; } }, { data: 'brandName', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'companyCode', createdCell: function (td) { $(td).addClass('text-start'); } }]
    });

    $(document).on('click', '.js-brand-edit', function () {
        var id = $(this).data('id');
        if (!id) return;
        $.get('/Brand/GetById', { id: id }, function (item) {
            if (!item) return;
            $('#Id').val(item.id ?? item.autoId ?? id);
                $('#BrandName').val(item.brandName ?? '');
                $('#CompanyCode').val(item.companyCode).trigger('change');
        });
    });

    $(document).on('click', '.js-brand-save', function () {
        $.post('/Brand/Save', $('#brand-form').serialize(), function (res) {
            if (res.isSuccess) {
                toastr.success(res.message);
                $('#brand-form')[0].reset();
                $('#Id').val('');
                if (grid) grid.ajax.reload(null, false);
            } else {
                toastr.error(res.message);
            }
        });
    });

    $(document).on('click', '.js-brand-clear', function () {
        $('#brand-form')[0].reset();
        $('#Id').val('');
    });
});
