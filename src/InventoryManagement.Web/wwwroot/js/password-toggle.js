// ===== Show / hide password =====
//
// The eye button next to a password field switches it between dots and plain text.
// aria-pressed and the label (data-show-label / data-hide-label, already translated)
// tell screen readers which state it's in. The password goes back to dots before
// the form is sent, so the browser never saves it as plain text.
(function () {
    document.querySelectorAll('.password-toggle').forEach(function (button) {
        var input = document.getElementById(button.getAttribute('aria-controls'));
        if (!input) {
            return;
        }

        function setVisible(visible) {
            input.type = visible ? 'text' : 'password';
            button.setAttribute('aria-pressed', String(visible));
            button.setAttribute('aria-label', button.getAttribute(visible ? 'data-hide-label' : 'data-show-label'));
        }

        button.hidden = false;

        button.addEventListener('click', function () {
            setVisible(input.type === 'password');
            // Keep typing where the cursor was.
            input.focus();
        });

        if (input.form) {
            input.form.addEventListener('submit', function () {
                setVisible(false);
            });
        }
    });
})();
