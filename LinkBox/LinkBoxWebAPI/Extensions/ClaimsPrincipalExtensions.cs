using System.Security.Claims;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Services.Exceptions;

namespace LinkBoxWebAPI.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        if (user == null || !user.Identity?.IsAuthenticated == true)
        {
            throw new UnauthorizedException("User is not authenticated.");
        }

        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? user.FindFirst("sub")?.Value
                          ?? user.FindFirst("userId")?.Value
                          ?? user.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            throw new UnauthorizedException("User ID claim is missing or invalid in JWT token.");
        }

        return userId;
    }

    public static string GetUserEmail(this ClaimsPrincipal user)
    {
        if (user == null || !user.Identity?.IsAuthenticated == true)
        {
            throw new UnauthorizedException("User is not authenticated.");
        }

        return user.FindFirst(ClaimTypes.Email)?.Value
               ?? user.FindFirst("email")?.Value
               ?? string.Empty;
    }

    public static UserRole GetUserRole(this ClaimsPrincipal user)
    {
        if (user == null || !user.Identity?.IsAuthenticated == true)
        {
            return UserRole.User;
        }

        var roleClaim = user.FindFirst(ClaimTypes.Role)?.Value
                        ?? user.FindFirst("role")?.Value;

        if (Enum.TryParse<UserRole>(roleClaim, true, out var role))
        {
            return role;
        }

        return UserRole.User;
    }
}
