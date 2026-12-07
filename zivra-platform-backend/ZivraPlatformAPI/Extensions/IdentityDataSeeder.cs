using Microsoft.AspNetCore.Identity;
using ZivraPlatformAPI.Models.Entity;

namespace ZivraPlatformAPI.Extensions;

public static class IdentityDataSeeder
{
    public static readonly string[] Roles = { "Administrator", "Therapist", "Patient" };

    /// <summary>
    /// Ensures the application roles exist and, when no Administrator account exists yet,
    /// creates a bootstrap admin from the ADMIN_EMAIL and ADMIN_PASSWORD environment variables.
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentityDataSeeder));
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<User>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        if ((await userManager.GetUsersInRoleAsync("Administrator")).Any())
        {
            return;
        }

        var email = Environment.GetEnvironmentVariable("ADMIN_EMAIL");
        var password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("No Administrator account exists and ADMIN_EMAIL/ADMIN_PASSWORD are not set; skipping default admin seeding.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new User
            {
                Email = email,
                UserName = email,
                FirstName = "System",
                LastName = "Administrator"
            };

            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Failed to create default admin: " + string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        await userManager.AddToRoleAsync(admin, "Administrator");
        logger.LogInformation("Seeded default Administrator account {Email}.", email);
    }
}
