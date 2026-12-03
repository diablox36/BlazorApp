using BlazorApp.Data;

namespace BlazorApp.Services;

public class LoginAttemptRecorder(ApplicationDbContext db)
{
    public async Task RecordAsync(string? userId, string authenticationMethod, bool succeeded)
    {
        db.LoginAttempts.Add(new LoginAttempt
        {
            UserId = userId,
            AttemptedAtUtc = DateTimeOffset.UtcNow,
            Succeeded = succeeded,
            AuthenticationMethod = authenticationMethod
        });

        await db.SaveChangesAsync();
    }
}
