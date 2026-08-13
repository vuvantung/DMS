namespace DMS.Application.Common;

public sealed class AuthenticationOptions
{
    public const string SectionName = "Authentication";

    public int SessionDurationHours { get; set; } = 8;

    /// <summary>
    /// Session length when the user checks "remember me" on login.
    /// </summary>
    public int RememberMeDurationDays { get; set; } = 14;

    public int MaxFailedLoginAttempts { get; set; } = 5;

    public int LockoutMinutes { get; set; } = 15;

    public int MinimumPasswordLength { get; set; } = 8;
}
