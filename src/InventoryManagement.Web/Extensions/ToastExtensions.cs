using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace InventoryManagement.Web.Extensions;

public enum ToastKind
{
    Success,
    Error
}

/// <summary>
/// A one-time message shown as a toast on the next page (TempData survives one redirect).
/// _Layout reads it, and wwwroot/js/toast.js shows it.
/// </summary>
public static class ToastExtensions
{
    private const string KindKey = "ToastKind";
    private const string MessageKey = "ToastMessage";

    public static void SetToast(this ITempDataDictionary tempData, ToastKind kind, string message)
    {
        tempData[KindKey] = kind == ToastKind.Success ? "success" : "error";
        tempData[MessageKey] = message;
    }

    /// <summary>Reads and removes the message, so it shows only once.</summary>
    public static (string Kind, string Message)? TakeToast(this ITempDataDictionary tempData)
    {
        return tempData[KindKey] is string kind && tempData[MessageKey] is string message
            ? (kind, message)
            : null;
    }
}
