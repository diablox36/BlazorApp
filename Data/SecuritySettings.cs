using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Data;

public class SecuritySettings
{
    public int Id { get; set; }

    [Range(1, 20)]
    public int MaxFailedAttempts { get; set; } = 5;

    [Range(1, 3600)]
    public int BaseAttemptDelaySeconds { get; set; } = 2;

    [Range(1, 86400)]
    public int MaxAttemptDelaySeconds { get; set; } = 300;

    [Range(8, 128)]
    public int MinimumPasswordLength { get; set; } = 12;

    public bool RequireUppercase { get; set; } = true;
    public bool RequireLowercase { get; set; } = true;
    public bool RequireDigit { get; set; } = true;
    public bool RequireNonAlphanumeric { get; set; } = true;

    [Range(0, 24)]
    public int PasswordHistoryCount { get; set; } = 5;

    [Range(1, 3650)]
    public int PasswordExpirationDays { get; set; } = 90;
}
