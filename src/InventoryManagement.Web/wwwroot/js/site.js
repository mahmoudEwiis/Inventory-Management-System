// ===== Confirm popup =====
//
// One popup (#confirm-dialog in _Layout) used two ways:
//
// 1. From markup: any form with data-confirm asks before submitting.
//      <form data-confirm="Message"
//            data-confirm-title="Delete product?"     (optional)
//            data-confirm-button="Delete">            (optional)
//
// 2. From JavaScript (e.g. the DataTables delete button):
//      confirmDialog({ title, message, button }).then(function (ok) { ... });
//
// Texts are set with textContent, so a product name with quotes or < > is shown
// as text, never run as code. Without JavaScript a form still submits, unconfirmed.
(function () {
    var dialog = document.getElementById('confirm-dialog');
    var supported = dialog && typeof dialog.showModal === 'function';

    var title = document.getElementById('confirm-title');
    var message = document.getElementById('confirm-message');
    var okButton = document.getElementById('confirm-ok');
    var resolvePending = null;

    window.confirmDialog = function (options) {
        if (!supported) {
            return Promise.resolve(window.confirm(options.message));
        }

        // Only one popup at a time: a second call cancels the first.
        if (resolvePending) {
            resolvePending(false);
        }

        title.textContent = options.title || 'Are you sure?';
        message.textContent = options.message || '';
        okButton.textContent = options.button || 'Confirm';
        dialog.returnValue = '';
        dialog.showModal();

        return new Promise(function (resolve) {
            resolvePending = resolve;
        });
    };

    if (!supported) {
        return;
    }

    // A click on the dimmed area around the popup counts as Cancel.
    dialog.addEventListener('click', function (event) {
        if (event.target === dialog) {
            dialog.close('cancel');
        }
    });

    // Runs after Cancel, Confirm, Escape or a backdrop click.
    dialog.addEventListener('close', function () {
        var resolve = resolvePending;
        resolvePending = null;
        if (resolve) {
            resolve(dialog.returnValue === 'confirm');
        }
    });

    document.addEventListener('submit', function (event) {
        var form = event.target;
        if (!form.hasAttribute('data-confirm')) {
            return;
        }

        event.preventDefault();
        window.confirmDialog({
            title: form.getAttribute('data-confirm-title'),
            message: form.getAttribute('data-confirm'),
            button: form.getAttribute('data-confirm-button')
        }).then(function (ok) {
            if (ok) {
                // form.submit() skips the submit event, so the popup doesn't open again.
                form.submit();
            }
        });
    });
})();
