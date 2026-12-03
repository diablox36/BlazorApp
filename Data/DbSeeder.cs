using Microsoft.AspNetCore.Identity;

namespace BlazorApp.Data;

public static class DbSeeder
{
    public const string Admin = "Administrator";
    public const string Residential = "ResidentialAttendant";
    public const string Business = "BusinessAttendant";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { Admin, Residential, Business })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await CreateUser(userManager, "Administrateur", "admin@lab.local", "Admin#12345", Admin);
        await CreateUser(userManager, "Utilisateur1", "user1@lab.local", "User1#12345", Residential);
        await CreateUser(userManager, "Utilisateur2", "user2@lab.local", "User2#12345", Business);
    }

    private static async Task CreateUser(UserManager<ApplicationUser> um,
        string userName, string email, string password, string role)
    {
        if (await um.FindByNameAsync(userName) != null) return;

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };

        var result = await um.CreateAsync(user, password);
        if (result.Succeeded)
            await um.AddToRoleAsync(user, role);
    }
}