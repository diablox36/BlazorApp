using Microsoft.AspNetCore.Identity;
namespace BlazorApp.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public int FailedPasswordAttempts { get; set; }
    public DateTimeOffset? NextPasswordAttemptAtUtc { get; set; }
    public bool MustResetPassword { get; set; }
    public DateTimeOffset? PasswordChangedAtUtc { get; set; }
}
