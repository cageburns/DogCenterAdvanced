using Microsoft.AspNetCore.Identity;

namespace DogCenterAdvanced.Configuration;

public static class DatabaseSeeder
{
    public static void SeedRoles(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = { "Admin", "Doctor", "User" };

        foreach (var role in roles)
        {
            var roleExists = roleManager.RoleExistsAsync(role).GetAwaiter().GetResult();

            if (!roleExists)
            {
                var result = roleManager.CreateAsync(new IdentityRole { Name = role }).GetAwaiter().GetResult();

                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create role {role}");
                }
            }
        }
    }


    public static void AssignAdminRole(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();

        string? email = configuration["SeedAdmin:Email"];
        string? password = configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new Exception("Admin credentials are missing");
        }

        var adminUser = userManager.FindByEmailAsync(email).GetAwaiter().GetResult();

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(adminUser, password).GetAwaiter().GetResult();

            if (!result.Succeeded)
            {
                throw new Exception(
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        var isInRole = userManager.IsInRoleAsync(adminUser, "Admin").GetAwaiter().GetResult();

        if (!isInRole)
        {
            var result = userManager.AddToRoleAsync(adminUser, "Admin").GetAwaiter().GetResult();

            if (!result.Succeeded)
            {
                throw new Exception("Failed to assign Admin role");
            }
        }
    }


    public static void AssignDemoRoles(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        var demoAccounts = new Dictionary<string, string>
        {
            { "admin@dogcenter.test", "Admin" },
            { "doctor@dogcenter.test", "Doctor" },
            { "user@dogcenter.test", "User" }
        };

        foreach (var account in demoAccounts)
        {
            var user = userManager.FindByEmailAsync(account.Key)
                .GetAwaiter()
                .GetResult();

            if (user != null)
            {
                var isInRole = userManager.IsInRoleAsync(user, account.Value)
                    .GetAwaiter()
                    .GetResult();

                if (!isInRole)
                {
                    var result = userManager.AddToRoleAsync(user, account.Value)
                        .GetAwaiter()
                        .GetResult();

                    if (!result.Succeeded)
                    {
                        throw new Exception($"Failed to assign {account.Value} role");
                    }
                }
            }
        }
    }
}