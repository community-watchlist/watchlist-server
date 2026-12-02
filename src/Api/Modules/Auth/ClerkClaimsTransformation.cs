using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Api.Modules.Auth;

public static class AppClaimTypes
{
    public const string UserId = "app:user_id";
}

public class ClerkClaimsTransformation(
    IUserProvisioningService userProvisioningService,
    IHttpContextAccessor httpContextAccessor) : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var identity = principal.Identities.FirstOrDefault(candidate => candidate.IsAuthenticated);
        if (identity is null || identity.HasClaim(claim => claim.Type == AppClaimTypes.UserId))
        {
            return principal;
        }

        var clerkId = identity.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(clerkId))
        {
            return principal;
        }

        var cancellationToken = httpContextAccessor.HttpContext?.RequestAborted ?? CancellationToken.None;
        var user = await userProvisioningService.GetOrCreateAsync(clerkId, cancellationToken);
        user.IfSome(provisionedUser =>
        {
            identity.AddClaim(new Claim(AppClaimTypes.UserId, provisionedUser.Id.Value.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Role, provisionedUser.Role.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Name, provisionedUser.Username));
        });

        return principal;
    }
}
