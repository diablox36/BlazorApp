namespace BlazorApp.Data;

public class PasswordHistory
{
    public long Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
