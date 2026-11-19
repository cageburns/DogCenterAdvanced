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
}