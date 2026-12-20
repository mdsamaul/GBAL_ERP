(function ($) {

    var BaseDelete = {
        modalSelector: "#baseDeleteModal",
        currentCallback: null,

        confirm: function (message, onConfirm) {
            var $modal = $(this.modalSelector);
            $modal.find(".title").text(message || "Are you sure you want to delete this item?");
            this.currentCallback = onConfirm;

            var modalInstance = bootstrap.Modal.getOrCreateInstance($modal[0]);
            modalInstance.show();
        }
    };

    window.BaseDelete = BaseDelete;

    $("body").on("click", ".js-base-delete-confirm", function () {
        var $modal = $(BaseDelete.modalSelector);
        var modalInstance = bootstrap.Modal.getInstance($modal[0]);

        if (typeof BaseDelete.currentCallback === "function") {
            BaseDelete.currentCallback();
        }

        if (modalInstance) modalInstance.hide();
    });

})(jQuery);