using BlazorApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Services;

public sealed class PasswordSecurityService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
{
    public async Task RecordPasswordChangeAsync(ApplicationUser user, string? previousPasswordHash)
    {
        var settings = await db.SecuritySettings.SingleOrDefaultAsync() ?? new SecuritySettings();
        if (settings.PasswordHistoryCount > 0 && !string.IsNullOrEmpty(previousPasswordHash))
        {
            db.PasswordHistory.Add(new PasswordHistory
            {
                UserId = user.Id,
                PasswordHash = previousPasswordHash,
                CreatedAtUtc = DateTimeOffset.UtcNow
            });

            var oldEntries = await db.PasswordHistory
                .Where(entry => entry.UserId == user.Id)
                .OrderByDescending(entry => entry.CreatedAtUtc)
                .Skip(Math.Max(settings.PasswordHistoryCount - 1, 0))
                .ToListAsync();
            db.PasswordHistory.RemoveRange(oldEntries);
        }

        user.PasswordChangedAtUtc = DateTimeOffset.UtcNow;
        user.FailedPasswordAttempts = 0;
        user.NextPasswordAttemptAtUtc = null;
        user.MustResetPassword = false;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Impossible d'enregistrer l'état de sécurité du mot de passe : {string.Join(", ", result.Errors.Select(error => error.Code))}");
    }
}
