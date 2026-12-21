namespace InventoryManagement.Web.Localization;

/// <summary>
/// The validation messages the form models use. Each is also a key in
/// SharedResource.ar.resx. An attribute's message is only translated when it is
/// set explicitly (ErrorMessage = ...), so every attribute in Models/ names one.
/// {0} is the field's [Display] name (translated too), {1} and {2} the limits.
/// </summary>
public static class ValidationMessages
{
    public const string Required = "The {0} field is required.";
    public const string MaxLength = "{0} can be at most {1} characters.";
    public const string Range = "{0} must be between {1} and {2}.";
    public const string Url = "{0} must be a full web address, starting with http:// or https://.";
    public const string Email = "Enter a valid email address.";
    public const string Phone = "Enter a valid phone number.";
}
