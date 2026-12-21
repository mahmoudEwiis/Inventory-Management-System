// jQuery Validation's built-in messages (used for the min, max and step attributes of
// number inputs) in the page's language. {0} is filled in by jQuery Validation itself.
(function ($) {
    if (!$ || !$.validator || !window.i18n) return;
    var texts = window.i18n;
    $.extend($.validator.messages, {
        number: texts['Please enter a valid number.'],
        min: $.validator.format(texts['Please enter a value greater than or equal to {0}.']),
        max: $.validator.format(texts['Please enter a value less than or equal to {0}.']),
        step: $.validator.format(texts['Please enter a multiple of {0}.'])
    });
})(window.jQuery);
