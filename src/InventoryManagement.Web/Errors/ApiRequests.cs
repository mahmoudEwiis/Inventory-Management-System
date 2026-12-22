namespace InventoryManagement.Web.Errors;

public static class ApiRequests
{
    /// <summary>
    /// True for a call to the JSON API from a script. Opening an API address in the
    /// browser itself (the Export link) asks for HTML, so it gets pages, not JSON.
    /// </summary>
    public static bool IsApiCall(this HttpRequest request) => request.IsApiCall(request.Path);

    /// <param name="path">The address first asked for, when the request now has another one (the error page's).</param>
    public static bool IsApiCall(this HttpRequest request, PathString path) =>
        path.StartsWithSegments("/api")
        && !request.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase);
}
