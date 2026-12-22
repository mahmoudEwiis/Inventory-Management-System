// ===== Translations =====
//
// t('English text', arg0, arg1, ...) gives the text in the page's language.
// The texts come from window.i18n, which _Layout fills from ClientTexts.cs.
// {0}, {1} ... are replaced by the arguments. A missing text shows the English key.
window.t = function (key) {
    var args = Array.prototype.slice.call(arguments, 1);
    var text = (window.i18n && window.i18n[key]) || key;
    return text.replace(/\{(\d+)\}/g, function (match, index) {
        return args[index] !== undefined ? String(args[index]) : match;
    });
};
// ===== Confirm popup =====
//
// One popup (#confirm-dialog in _Layout) used two ways:
//
// 1. From markup: any form with data-confirm asks before submitting.
//      <form data-confirm="Message"
//            data-confirm-title="Delete product?"     (optional)
//            data-confirm-button="Delete"             (optional)
//            data-confirm-plain>                       (optional: nothing is deleted, so no bin icon or red)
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

        title.textContent = options.title || t('Are you sure?');
        message.textContent = options.message || '';
        okButton.textContent = options.button || t('Confirm');
        dialog.classList.toggle('plain', !!options.plain);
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
            button: form.getAttribute('data-confirm-button'),
            plain: form.hasAttribute('data-confirm-plain')
        }).then(function (ok) {
            if (ok) {
                // form.submit() skips the submit event, so the popup doesn't open again.
                form.submit();
            }
        });
    });
})();
