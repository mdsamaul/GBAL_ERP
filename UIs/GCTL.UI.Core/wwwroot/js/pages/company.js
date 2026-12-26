$(function () {
    var grid = $.baseGrid.init({
        gridSelector: '#company-grid',
        ajaxUrl: '/Company/GetPaginatedData',
        ajaxType: 'POST',
        serverSide: true,
        pageLength: 10,
        order: [[0, 'desc']],
        columns: [{ data: 'companyCode', createdCell: function (td) { $(td).addClass('text-center'); }, render: function (data, type, row) { var idVal = row.companyCode ?? row.id ?? data; return '<a href="javascript:void(0)" class="js-company-edit text-primary fw-semibold" data-id="' + idVal + '">' + (data ?? '') + '</a>'; } }, { data: 'companyName', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'imgTitle', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'companyShortName', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'address1', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'address2', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'zipCode', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'city', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'state', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'country', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'phone1', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'phone2', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'fax', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'hotLine', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'email', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'uRL', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'regNo', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'tIN', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'backImage', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'baseCurrency', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'companyBanglaName', createdCell: function (td) { $(td).addClass('text-start'); } }, { data: 'addressBangla', createdCell: function (td) { $(td).addClass('text-start'); } }]
    });

    $(document).on('click', '.js-company-edit', function () {
        var id = $(this).data('id');
        if (!id) return;
        $.get('/Company/GetById', { id: id }, function (item) {
            if (!item) return;
            $('#Id').val(item.id ?? item.companyCode ?? id);
                $('#CompanyName').val(item.companyName ?? '');
                $('#ImgTitle').val(item.imgTitle ?? '');
                $('#CompanyShortName').val(item.companyShortName ?? '');
                $('#Address1').val(item.address1 ?? '');
                $('#Address2').val(item.address2 ?? '');
                $('#ZipCode').val(item.zipCode ?? '');
                $('#City').val(item.city ?? '');
                $('#State').val(item.state ?? '');
                $('#Country').val(item.country ?? '');
                $('#Phone1').val(item.phone1 ?? '');
                $('#Phone2').val(item.phone2 ?? '');
                $('#Fax').val(item.fax ?? '');
                $('#HotLine').val(item.hotLine ?? '');
                $('#Email').val(item.email ?? '');
                $('#URL').val(item.uRL ?? '');
                $('#RegNo').val(item.regNo ?? '');
                $('#TIN').val(item.tIN ?? '');
                $('#BackImage').val(item.backImage ?? '');
                $('#BaseCurrency').val(item.baseCurrency ?? '');
                $('#CompanyBanglaName').val(item.companyBanglaName ?? '');
                $('#AddressBangla').val(item.addressBangla ?? '');
        });
    });

    $(document).on('click', '.js-company-save', function () {
        $.post('/Company/Save', $('#company-form').serialize(), function (res) {
            if (res.isSuccess) {
                toastr.success(res.message);
                $('#company-form')[0].reset();
                $('#Id').val('');
                if (grid) grid.ajax.reload(null, false);
            } else {
                toastr.error(res.message);
            }
        });
    });

    $(document).on('click', '.js-company-clear', function () {
        $('#company-form')[0].reset();
        $('#Id').val('');
    });
});
