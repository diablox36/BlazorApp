using BlazorApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Services;

public sealed class SecurityPasswordValidator(ApplicationDbContext db, IPasswordHasher<ApplicationUser> passwordHasher)
    : IPasswordValidator<ApplicationUser>
{
    public async Task<IdentityResult> ValidateAsync(UserManager<ApplicationUser> manager, ApplicationUser user, string? password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordRequired",
                Description = "Le mot de passe est obligatoire."
            });
        }

        var settings = await db.SecuritySettings.AsNoTracking().SingleOrDefaultAsync();
        settings ??= new SecuritySettings();

        var errors = new List<IdentityError>();
        if (password.Length < settings.MinimumPasswordLength)
            errors.Add(Error("PasswordTooShort", $"Le mot de passe doit contenir au moins {settings.MinimumPasswordLength} caractères."));
        if (settings.RequireUppercase && !password.Any(char.IsUpper))
            errors.Add(Error("PasswordRequiresUpper", "Le mot de passe doit contenir une majuscule."));
        if (settings.RequireLowercase && !password.Any(char.IsLower))
            errors.Add(Error("PasswordRequiresLower", "Le mot de passe doit contenir une minuscule."));
        if (settings.RequireDigit && !password.Any(char.IsDigit))
            errors.Add(Error("PasswordRequiresDigit", "Le mot de passe doit contenir un chiffre."));
        if (settings.RequireNonAlphanumeric && !password.Any(character => !char.IsLetterOrDigit(character)))
            errors.Add(Error("PasswordRequiresNonAlphanumeric", "Le mot de passe doit contenir un caractère spécial."));

        if (errors.Count > 0)
            return IdentityResult.Failed(errors.ToArray());

        var hashes = new List<string>();
        if (!string.IsNullOrEmpty(user.PasswordHash))
            hashes.Add(user.PasswordHash);

        if (settings.PasswordHistoryCount > 0 && !string.IsNullOrEmpty(user.Id))
        {
            hashes.AddRange(await db.PasswordHistory.AsNoTracking()
                .Where(entry => entry.UserId == user.Id)
                .OrderByDescending(entry => entry.CreatedAtUtc)
                .Select(entry => entry.PasswordHash)
                .Take(settings.PasswordHistoryCount)
                .ToListAsync());
        }

        if (hashes.Any(hash => passwordHasher.VerifyHashedPassword(user, hash, password) != PasswordVerificationResult.Failed))
        {
            return IdentityResult.Failed(Error("PasswordReused", "Ce mot de passe a déjà été utilisé récemment."));
        }

        return IdentityResult.Success;
    }

    private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };
}
