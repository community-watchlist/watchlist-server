using System.Security.Claims;
using Api.Modules.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace Api.Modules;

public static class AuthModule
{
    public static void AddAuthServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var authority = configuration["Clerk:Authority"];
        var authorizedParties = configuration
            .GetSection("Clerk:AuthorizedParties")
            .Get<string[]>()?
            .Select(origin => NormalizeOrigin(origin, "Clerk:AuthorizedParties"))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray() ?? [];
        var audience = configuration["Clerk:Audience"];

        if (environment.IsProduction())
        {
            if (string.IsNullOrWhiteSpace(authority)
                || !Uri.TryCreate(authority, UriKind.Absolute, out var authorityUri)
                || authorityUri.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException(
                    "Clerk:Authority must be configured as an HTTPS URL in production.");
            }

            if (string.IsNullOrWhiteSpace(configuration["Clerk:SecretKey"]))
            {
                throw new InvalidOperationException(
                    "Clerk:SecretKey must be configured in production for lazy user provisioning.");
            }

            if (authorizedParties.Length == 0)
            {
                throw new InvalidOperationException(
                    "Configure Clerk:AuthorizedParties in production.");
            }
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.RequireHttpsMetadata = true;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidateAudience = !string.IsNullOrWhiteSpace(audience),
                    ValidAudience = audience,
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.Principal is not { } principal
                            || string.IsNullOrWhiteSpace(principal.FindFirst("sub")?.Value))
                        {
                            context.Fail("The Clerk token is missing its subject.");
                            return Task.CompletedTask;
                        }

                        if (string.IsNullOrWhiteSpace(principal.FindFirst("sid")?.Value))
                        {
                            context.Fail("Only Clerk session tokens are accepted.");
                            return Task.CompletedTask;
                        }

                        var authorizedParty = principal.FindFirst("azp")?.Value;
                        if (authorizedParty is not null
                            && (!TryNormalizeOrigin(authorizedParty, out var normalizedParty)
                                || !authorizedParties.Contains(
                                    normalizedParty,
                                    StringComparer.OrdinalIgnoreCase)))
                        {
                            context.Fail(
                                "The Clerk token's authorized party is not in Clerk:AuthorizedParties.");
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddHttpClient("ClerkBackendApi", client =>
        {
            client.BaseAddress = new Uri("https://api.clerk.com/");
        });
        services.AddHttpContextAccessor();
        services.AddScoped<IUserProvisioningService, ClerkUserProvisioningService>();

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireClaim(AppClaimTypes.UserId)
                .Build();
        });

        services.AddScoped<IClaimsTransformation, ClerkClaimsTransformation>();
    }

    private static string NormalizeOrigin(string origin, string configurationKey)
    {
        if (!TryNormalizeOrigin(origin, out var normalizedOrigin))
        {
            throw new InvalidOperationException(
                $"{configurationKey} must contain valid HTTP or HTTPS origins without paths.");
        }

        return normalizedOrigin;
    }

    private static bool TryNormalizeOrigin(string origin, out string normalizedOrigin)
    {
        if (Uri.TryCreate(origin, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && uri.AbsolutePath == "/"
            && string.IsNullOrEmpty(uri.Query)
            && string.IsNullOrEmpty(uri.Fragment))
        {
            normalizedOrigin = uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
            return true;
        }

        normalizedOrigin = string.Empty;
        return false;
    }
}