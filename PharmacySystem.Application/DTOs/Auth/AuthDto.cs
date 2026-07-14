namespace PharmacySystem.Application.DTOs.Auth;

/// <summary>
/// Contains the credentials required to authenticate a user.
/// </summary>
public sealed record LoginRequest
{
    /// <summary>Gets or sets the user's email address.</summary>
    public string Email { get; set; } = default!;

    /// <summary>Gets or sets the user's plain-text password.</summary>
    public string Password { get; set; } = default!;
}

/// <summary>
/// Contains the information required to register a user account.
/// </summary>
public sealed record RegisterRequest
{
    /// <summary>Gets or sets the unique username.</summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>Gets or sets the unique email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the plain-text password to hash and store.</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>Gets or sets the user's full display name.</summary>
    public string FullName { get; set; } = string.Empty;
}

/// <summary>
/// Represents a successful authentication response.
/// </summary>
public sealed record TokenResponse
{
    /// <summary>Gets or sets the encoded JWT access token.</summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>Gets or sets the UTC time at which the token expires.</summary>
    public DateTime ExpiresAtUtc { get; set; }

    /// <summary>Gets or sets the authenticated user's identifier.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the authenticated user's email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the roles assigned to the user.</summary>
    public string Roles { get; set; } 
}
