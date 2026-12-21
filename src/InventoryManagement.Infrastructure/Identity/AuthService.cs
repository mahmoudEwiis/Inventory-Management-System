using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthService(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public async Task<SignInOutcome> SignInAsync(string email, string password, bool rememberMe, CancellationToken cancellationToken = default)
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
