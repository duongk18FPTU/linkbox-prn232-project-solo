namespace LinkBox.Services.Interfaces;

public interface IGoogleIdentityVerifier
{
    Task<VerifiedGoogleIdentity?> VerifyAsync(
        string accessToken,
        CancellationToken cancellationToken = default);
}

public sealed record VerifiedGoogleIdentity(
    string Subject,
    string Email,
    string? Name,
    string? AvatarUrl);
