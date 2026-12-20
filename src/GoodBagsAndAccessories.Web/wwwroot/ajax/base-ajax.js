function ajaxRequest(options) {
    var settings = $.extend({
        url: '',
        method: 'GET',
        data: {},
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        async: true,
        targetSelector: null,
        targetProperty: 'val',
        targetAttr: null,
        loaderSelector: null,
        disableSelector: null,
        showSuccessToastr: false,
        showErrorToastr: true,
        confirmBefore: false,
        confirmMessage: 'Are you sure?',
        resetFormSelector: null,
        redirectUrl: null,
        successCallback: null,
        errorCallback: null,
        completeCallback: null,
        beforeSend: null
    }, options);

    function execute() {

        if (settings.disableSelector) {
            $(settings.disableSelector).prop('disabled', true);
        }
        if (settings.loaderSelector) {
            $(settings.loaderSelector).show();
        }

        return $.ajax({
            url: settings.url,
            type: settings.method,
            data: settings.data,
            contentType: settings.method === 'GET' ? undefined : settings.contentType,
            async: settings.async,
            beforeSend: function (xhr) {
                if (typeof settings.beforeSend === 'function') {
                    settings.beforeSend(xhr);
                }
            },
            success: function (response) {

                if (settings.targetSelector) {
                    var $target = $(settings.targetSelector);

                    switch (settings.targetProperty) {
                        case 'val':
                            $target.val(response);
                            break;
                        case 'html':
                            $target.html(response);
                            break;
                        case 'text':
                            $target.text(response);
                            break;
                        case 'append':
                            $target.append(response);
                            break;
                        case 'prepend':
                            $target.prepend(response);
                            break;
                        case 'attr':
                            if (settings.targetAttr) {
                                $target.attr(settings.targetAttr, response);
                            }
                            break;
                        case 'prop':
                            if (settings.targetAttr) {
                                $target.prop(settings.targetAttr, response);
                            }
                            break;
                    }
                }

                if (settings.showSuccessToastr && response && response.message && typeof toastr !== 'undefined') {
                    toastr.success(response.message);
                }

                if (settings.resetFormSelector) {
                    $(settings.resetFormSelector)[0].reset();
                }

                if (settings.redirectUrl) {
                    window.location.href = (window.resolveUrl ? window.resolveUrl(settings.redirectUrl) : settings.redirectUrl);
                }

                if (typeof settings.successCallback === 'function') {
                    settings.successCallback(response);
                }
            },
            error: function (xhr) {
                console.error("AJAX Error [" + settings.method + " " + settings.url + "]:", xhr.responseText);

                if (settings.showErrorToastr && typeof toastr !== 'undefined') {
                    var errMsg = 'Something went wrong!';
                    try {
                        var parsed = JSON.parse(xhr.responseText);
                        errMsg = parsed.message || parsed.Message || errMsg;
                    } catch (e) {
                        if (xhr.status === 403) {
                            errMsg = 'You do not have permission to perform this action.';
                        }
                    }
                    toastr.error(errMsg);
                }

                if (typeof settings.errorCallback === 'function') {
                    settings.errorCallback(xhr);
                }
            },
            complete: function (xhr) {
                if (settings.disableSelector) {
                    $(settings.disableSelector).prop('disabled', false);
                }
                if (settings.loaderSelector) {
                    $(settings.loaderSelector).hide();
                }
                if (typeof settings.completeCallback === 'function') {
                    settings.completeCallback(xhr);
                }
            }
        });
    }

    if (settings.confirmBefore) {
        if (typeof Swal !== 'undefined') {
            return Swal.fire({
                title: settings.confirmMessage,
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Yes',
                cancelButtonText: 'Cancel'
            }).then(function (result) {
                if (result.isConfirmed) {
                    return execute();
                }
                return $.Deferred().reject('cancelled').promise();
            });
        } else if (confirm(settings.confirmMessage)) {
            return execute();
        }
        return $.Deferred().reject('cancelled').promise();
    } else {
        return execute();
    }
}
