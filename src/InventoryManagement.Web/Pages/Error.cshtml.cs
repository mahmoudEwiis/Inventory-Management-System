using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages;

/// <summary>
/// What a user sees when something fails: a general message and a reference number,
/// never the technical details. The number is also in the log, next to the error.
/// </summary>
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
// Also before signing in: signing in can fail as well.
[AllowAnonymous]
public class ErrorModel : PageModel
{
    private readonly ILogger<ErrorModel> _logger;

    public ErrorModel(ILogger<ErrorModel> logger) => _logger = logger;

    public bool IsNotFound { get; private set; }

    /// <summary>Set only for an unexpected error, so the user can report it.</summary>
    public string? Reference { get; private set; }

    /// <summary>The page that failed, for the Try again button.</summary>
    public string? RetryUrl { get; private set; }

    public void OnGet(int? code) => Load(code);

    // The page is shown with the failed request's method, so a failed form comes here.
    public void OnPost(int? code) => Load(code);

    private void Load(int? code)
    {
        IsNotFound = code == StatusCodes.Status404NotFound;
        if (IsNotFound)
        {
            return;
        }

        var failed = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        var path = failed?.Path ?? HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
        RetryUrl = Url.IsLocalUrl(path) ? path : null;

        if (failed is not null)
        {
            Reference = Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier;
            _logger.LogError("Showed the error page for {Path}: {Error}. Reference: {Reference}",
                failed.Path, failed.Error.GetBaseException().Message, Reference);
        }
    }
}
