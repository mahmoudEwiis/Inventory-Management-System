// The button in the SKU box: asks the server for a free code made from the
// category and the product name, and writes it in the box. It can still be edited,
// and saving checks again that no other product uses it.
(function () {
    'use strict';

    var button = document.getElementById('generate-sku');
    var sku = document.getElementById('Product_Sku');
    var name = document.getElementById('Product_Name');
    var category = document.getElementById('Product_CategoryId');
    var message = document.getElementById('sku-message');

    button.hidden = false;

    button.addEventListener('click', function () {
        message.textContent = '';

        if (!name.value.trim() || !category.value) {
            message.textContent = t('Type the product name and choose a category first.');
            (name.value.trim() ? category : name).focus();
            return;
        }

        var query = { name: name.value.trim(), categoryId: category.value };
        if (button.dataset.product) {
            query.productId = button.dataset.product;
        }

        button.disabled = true;
        $.getJSON('/api/product/sku', query)
            .done(function (response) {
                sku.value = response.sku;
                $(sku).valid(); // clears an old error under the box
            })
            .fail(function (xhr) {
                message.textContent = (xhr.responseJSON && xhr.responseJSON.message)
                    || t('Could not generate a code. Please try again.');
            })
            .always(function () {
                button.disabled = false;
                sku.focus();
            });
    });
})();
