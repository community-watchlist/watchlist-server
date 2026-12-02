using System.Security.Claims;
using Application.Common.Interfaces.Queries.Users;
using Application.Users.Commands;
using Domain.Users;
using LanguageExt;
using MediatR;
using Microsoft.AspNetCore.Authentication;

namespace Api.Modules.Auth;

public static class AppClaimTypes
{
    public const string UserId = "app:user_id";
}

public class ClerkClaimsTransformation(
    IUserQueries userQueries,
    ISender sender) : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity || !identity.IsAuthenticated)
        {
            return principal;
        }

        if (identity.HasClaim(c => c.Type == AppClaimTypes.UserId))
        {
            return principal;
        }

        var clerkId = principal.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(clerkId))
        {
            return principal;
        }

        var existingUser = await userQueries.GetByClerkId(clerkId, CancellationToken.None);

        var userOption = await existingUser.MatchAsync(
            u => Option<User>.Some(u),
            async () =>
            {
                var email = principal.FindFirstValue("email");
                if (string.IsNullOrWhiteSpace(email))
                {
                    return Option<User>.None;
                }

                var emailVerified = principal.FindFirstValue("email_verified");
                var isVerified = string.Equals(emailVerified, "true", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(emailVerified, "verified", StringComparison.OrdinalIgnoreCase);

                if (!isVerified)
                {
                    return Option<User>.None;
                }

                var suffix = clerkId[^Math.Min(8, clerkId.Length)..];
                var username = principal.FindFirstValue("username") ?? $"user_{suffix}";

                var displayName = principal.FindFirstValue("full_name")
                                  ?? principal.FindFirstValue("first_name");

                var command = new CreateUserCommand
                {
                    ClerkId = clerkId,
                    Username = username,
                    DisplayName = displayName,
                    Email = email
                };

                var result = await sender.Send(command, CancellationToken.None);

                return await result.MatchAsync(
                    u => Option<User>.Some(u),
                    async _ =>
                    {
                        // Якщо інший паралельний запит уже створив цього юзера
                        var byClerk = await userQueries.GetByClerkId(clerkId, CancellationToken.None);
                        if (byClerk.IsSome)
                        {
                            return byClerk;
                        }

                        // Якщо була колізія username — пробуємо з коротким випадковим суфіксом
                        var retryCommand = command with
                        {
                            Username = $"user_{Guid.NewGuid().ToString("N")[..8]}"
                        };

                        var retryResult = await sender.Send(retryCommand, CancellationToken.None);
                        return retryResult.Match(
                            u => Option<User>.Some(u),
                            _ => Option<User>.None);
                    });
            });

        userOption.IfSome(user =>
        {
            identity.AddClaim(new Claim(AppClaimTypes.UserId, user.Id.Value.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.ToString()));

            if (!string.IsNullOrWhiteSpace(user.Username))
            {
                identity.AddClaim(new Claim(ClaimTypes.Name, user.Username));
            }
        });

        return principal;
    }
}