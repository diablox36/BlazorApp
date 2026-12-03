using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
        var db = services.GetRequiredService<ApplicationDbContext>();
        if (!await db.SecuritySettings.AnyAsync())
        {
            db.SecuritySettings.Add(new SecuritySettings());
            await db.SaveChangesAsync();
        }

        var usersWithoutPasswordAge = await db.Users
            .Where(user => user.PasswordHash != null && user.PasswordChangedAtUtc == null)
            .ToListAsync();
        foreach (var user in usersWithoutPasswordAge)
            user.PasswordChangedAtUtc = DateTimeOffset.UtcNow;
        if (usersWithoutPasswordAge.Count > 0)
            await db.SaveChangesAsync();

        foreach (var role in new[] { Admin, Residential, Business })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await CreateUser(userManager, "Administrateur", "admin@lab.local", "Admin#1234567", Admin);
        await CreateUser(userManager, "Utilisateur1", "user1@lab.local", "User1#1234567", Residential);
        await CreateUser(userManager, "Utilisateur2", "user2@lab.local", "User2#1234567", Business);
    }

    private static async Task CreateUser(UserManager<ApplicationUser> um,
        string userName, string email, string password, string role)
    {
        if (await um.FindByNameAsync(userName) != null) return;

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true,
            PasswordChangedAtUtc = DateTimeOffset.UtcNow
        };

        var result = await um.CreateAsync(user, password);
        if (result.Succeeded)
            await um.AddToRoleAsync(user, role);
    }
}