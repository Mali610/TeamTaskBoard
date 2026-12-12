using System.Security.Claims;

namespace TeamTaskBoard.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string? GetFirebaseUid(this ClaimsPrincipal user)
    {
        return user.FindFirstValue("user_id")
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public static string GetEmail(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Email)
            ?? user.FindFirstValue("email")
            ?? string.Empty;
    }
}
