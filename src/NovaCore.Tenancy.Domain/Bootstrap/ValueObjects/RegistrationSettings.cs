namespace NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

/// <summary>
/// How accounts are created for an app
/// </summary>
public sealed class RegistrationSettings
{
    /// <summary>Whether an administrator must approve an account before it can sign in</summary>
    public bool? RequireApproval { get; set; }
    /// <summary>Rules of the user fields</summary>
    public RegistrationFields? Fields { get; set; }
}
