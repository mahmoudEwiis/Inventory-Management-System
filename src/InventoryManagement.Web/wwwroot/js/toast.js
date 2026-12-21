// Toastr settings for every page, plus the message a page left for after a redirect.
//   C#:   TempData.SetToast(ToastKind.Success, "Category deleted.");  then RedirectToPage(...)
//   HTML: _Layout renders it as <div id="page-toast" data-kind="success" data-message="...">
(function () {
    'use strict';

    toastr.options = {
        // Right-to-left (Arabic): toasts on the left, close button and text mirrored.
        positionClass: document.dir === 'rtl' ? 'toast-bottom-left' : 'toast-bottom-right',
        rtl: document.dir === 'rtl',
        closeButton: true,
        timeOut: 3000,
        // Messages can contain user text (a category name), so show it as text, never HTML.
        escapeHtml: true
    };

    var pending = document.getElementById('page-toast');
    if (pending && (pending.dataset.kind === 'success' || pending.dataset.kind === 'error')) {
        toastr[pending.dataset.kind](pending.dataset.message);
    }
})();
