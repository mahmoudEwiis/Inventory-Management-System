using InventoryManagement.Application.Models;

namespace InventoryManagement.Application.Interfaces;

/// <summary>Signing in and out. The Web layer never touches ASP.NET Core Identity directly.</summary>
public interface IAuthService
{
    /// <summary>
    /// Checks the email and password and, if they match, signs the user in with
    /// the auth cookie. Too many wrong passwords lock the account for a while.
    /// </summary>
    /// <param name="rememberMe">Keep the user signed in after the browser closes.</param>
    Task<SignInOutcome> SignInAsync(string email, string password, bool rememberMe, CancellationToken cancellationToken = default);

    Task SignOutAsync();
}
