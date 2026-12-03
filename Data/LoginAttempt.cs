namespace BlazorApp.Data;

public class LoginAttempt
{
    public long Id { get; set; }

    public string? UserId { get; set; }

    public DateTimeOffset AttemptedAtUtc { get; set; }

    public bool Succeeded { get; set; }

    public string AuthenticationMethod { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }
}
