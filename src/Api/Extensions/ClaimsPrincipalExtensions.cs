using System.Security.Claims;
using Api.Modules.Auth;
using Domain.Users;

namespace Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static UserId GetUserId(this HttpContext context)
    {
        var claimValue = context.User.FindFirstValue(AppClaimTypes.UserId);

        return Guid.TryParse(claimValue, out var guid)
            ? new UserId(guid)
            : UserId.Empty();
    }

    public static string? GetClerkId(this HttpContext context)
        => context.User.FindFirstValue("sub");

    public static string? GetUserRole(this HttpContext context)
        => context.User.FindFirstValue(ClaimTypes.Role);

    public static string? GetUsername(this HttpContext context)
        => context.User.FindFirstValue(ClaimTypes.Name);
}