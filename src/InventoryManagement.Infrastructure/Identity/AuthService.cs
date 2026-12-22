using System.Data.Common;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ILogger<AuthService> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<SignInOutcome> SignInAsync(string email, string password, bool rememberMe, CancellationToken cancellationToken = default)
    {
        try
        {
            return await CheckAndSignInAsync(email, password, rememberMe);
        }
        // EF Core wraps connection problems that may pass in an InvalidOperationException.
        catch (Exception ex) when (ex is DbException || ex.InnerException is DbException)
        {
            _logger.LogError(ex, "Sign-in failed: the database can't be used.");
            return SignInOutcome.Unavailable;
        }
    }

    private async Task<SignInOutcome> CheckAndSignInAsync(string email, string password, bool rememberMe)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            return SignInOutcome.Failed;
        }

        // lockoutOnFailure: after too many wrong passwords the account is locked
        // for a while (see the lockout options in DependencyInjection).
        var result = await _signInManager.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return SignInOutcome.Succeeded;
        }

        return result.IsLockedOut ? SignInOutcome.LockedOut : SignInOutcome.Failed;
    }

    public Task SignOutAsync() => _signInManager.SignOutAsync();
}
