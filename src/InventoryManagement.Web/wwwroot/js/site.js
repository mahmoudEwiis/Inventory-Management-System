// Confirm popup for any form marked with data-confirm.
//
//   <form data-confirm="Message"
//         data-confirm-title="Delete product?"     (optional)
//         data-confirm-button="Delete">            (optional)
//
// The texts come from HTML attributes (already encoded by Razor) and are set
// with textContent, so a product name with quotes or < > is shown as text,
// never run as code. Without JavaScript the form still submits, just unconfirmed.
(function () {
    var dialog = document.getElementById('confirm-dialog');
    if (!dialog || typeof dialog.showModal !== 'function') {
        return;
    }

    var title = document.getElementById('confirm-title');
    var message = document.getElementById('confirm-message');
    var okButton = document.getElementById('confirm-ok');
    var pendingForm = null;

    document.addEventListener('submit', function (event) {
        var form = event.target;
        if (!form.hasAttribute('data-confirm')) {
            return;
        }

        event.preventDefault();
        pendingForm = form;
        title.textContent = form.getAttribute('data-confirm-title') || 'Are you sure?';
        message.textContent = form.getAttribute('data-confirm');
        okButton.textContent = form.getAttribute('data-confirm-button') || 'Confirm';
        dialog.returnValue = '';
        dialog.showModal();
    });

    // A click on the dimmed area around the popup counts as Cancel.
    dialog.addEventListener('click', function (event) {
        if (event.target === dialog) {
            dialog.close('cancel');
        }
    });

    // Runs after Cancel, Confirm, Escape or a backdrop click.
    dialog.addEventListener('close', function () {
        var form = pendingForm;
        pendingForm = null;
        if (form && dialog.returnValue === 'confirm') {
            // form.submit() skips the submit event, so the popup doesn't open again.
            form.submit();
        }
    });
})();
