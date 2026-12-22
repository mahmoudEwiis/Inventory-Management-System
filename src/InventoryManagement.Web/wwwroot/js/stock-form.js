// Adjust Stock form: says what the number means for the chosen reason and shows
// the quantity it leads to. The server checks everything again.
(function () {
    'use strict';

    var form = document.getElementById('stock-form');
    var reason = document.getElementById('Form_Reason');
    var quantity = document.getElementById('Form_Quantity');
    var label = document.getElementById('quantity-label');
    var hint = document.getElementById('quantity-hint');
    var button = form.querySelector('button[type="submit"]');

    var current = Number(form.dataset.quantity);
    var removing = form.dataset.removing.split(',');
    var defaultHint = hint.textContent;

    function update() {
        var isCount = reason.value === form.dataset.count;
        label.textContent = isCount ? t('Quantity you counted') : t('Quantity');

        var value = Number(quantity.value);
        if (!reason.value || quantity.value === '' || !Number.isInteger(value) || value < 0) {
            hint.textContent = defaultHint;
            return;
        }

        var result = isCount ? value : removing.indexOf(reason.value) >= 0 ? current - value : current + value;
        hint.textContent = result < 0 ? t('Only {0} in stock.', current) : t('New quantity: {0}', result);
    }

    reason.addEventListener('change', update);
    quantity.addEventListener('input', update);
    update();

    // A double click must not save the movement twice.
    form.addEventListener('submit', function (event) {
        if (!event.defaultPrevented && window.jQuery(form).valid()) {
            button.disabled = true;
        }
    });

    // Coming back with the browser's Back button: usable again.
    window.addEventListener('pageshow', function () { button.disabled = false; });
})();
