using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Infrastructure.Identity;

/// <summary>
/// Creates the first account, so someone can sign in to a new database.
/// Reads the "SeedAdmin" settings (Email, Password, DisplayName) and does nothing
/// once any user exists, or when they aren't set.
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(AdminSeeder));
        var config = provider.GetRequiredService<IConfiguration>().GetSection("SeedAdmin");

        var email = config["Email"];
        var password = config["Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        try
        {
            var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
            if (await userManager.Users.AnyAsync())
            {
                return;
            }

            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = config["DisplayName"] ?? "Admin"
            };

            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
            {
                logger.LogInformation("Created the first account, {Email}.", email);
            }
            else
            {
                logger.LogWarning("Could not create the first account: {Errors}",
                    string.Join(" ", result.Errors.Select(e => e.Description)));
            }
        }
        catch (Exception ex)
        {
            // Usually a database without the Identity tables yet.
            logger.LogWarning(ex, "Could not create the first account. Has 'dotnet ef database update' been run?");
        }
    }
}
