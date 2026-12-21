using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace InventoryManagement.Web.Localization;

/// <summary>
/// Translates the messages model binding writes itself, before any validation
/// attribute runs, e.g. "The field Price must be a number." (also used by the
/// browser-side check on number inputs).
/// </summary>
public class LocalizedModelBindingMessages : IConfigureOptions<MvcOptions>
{
    private readonly IStringLocalizerFactory _localizerFactory;

    public LocalizedModelBindingMessages(IStringLocalizerFactory localizerFactory)
    {
        _localizerFactory = localizerFactory;
    }

    public void Configure(MvcOptions options)
    {
        var L = _localizerFactory.Create(typeof(SharedResource));
        var messages = options.ModelBindingMessageProvider;

        messages.SetValueMustBeANumberAccessor(field => L["The field {0} must be a number.", field]);
        messages.SetAttemptedValueIsInvalidAccessor((value, field) => L["The value '{0}' is not valid for {1}.", value, field]);
        messages.SetValueIsInvalidAccessor(value => L["The value '{0}' is invalid.", value]);
        messages.SetValueMustNotBeNullAccessor(field => L["The {0} field is required.", field]);
        messages.SetMissingBindRequiredValueAccessor(field => L["The {0} field is required.", field]);
        messages.SetMissingKeyOrValueAccessor(() => L["A value is required."]);
        messages.SetUnknownValueIsInvalidAccessor(field => L["The value is not valid for {0}.", field]);
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => L["The value '{0}' is not valid.", value]);
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => L["The value is not valid."]);
        messages.SetNonPropertyValueMustBeANumberAccessor(() => L["The field must be a number."]);
        messages.SetMissingRequestBodyRequiredValueAccessor(() => L["A value is required."]);
    }
}
