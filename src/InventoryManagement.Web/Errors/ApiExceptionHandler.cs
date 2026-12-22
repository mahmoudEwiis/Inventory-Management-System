using System.Globalization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Errors;

/// <summary>
/// An unexpected error in the API answers 500 { success, message } with a general
/// message; the details only go to the log. Pages use Pages/Error instead.
/// </summary>
public class ApiExceptionHandler : IExceptionHandler
{
    private readonly IStringLocalizer<SharedResource> L;
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(IStringLocalizer<SharedResource> localizer, ILogger<ApiExceptionHandler> logger)
    {
        L = localizer;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // By now the request's own path is already the error page's.
        var path = httpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path ?? httpContext.Request.Path;
        if (!httpContext.Request.IsApiCall(path))
        {
            return false;
        }

        // ASP.NET Core doesn't log an exception that a handler took care of.
        _logger.LogError(exception, "Unhandled exception in {Method} {Path}.",
            httpContext.Request.Method, path);

        // This runs outside the localization middleware, so set the request's language again.
        var culture = httpContext.Features.Get<IRequestCultureFeature>()?.RequestCulture.UICulture;
        if (culture is not null)
        {
            CultureInfo.CurrentUICulture = culture;
        }

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(
            new { success = false, message = L["Something went wrong. Please try again in a few minutes."].Value },
            cancellationToken);
        return true;
    }
}
