using System.Security.Claims;
using System.Text.Encodings.Web;
using Api.Modules.Auth;
using Application.Common.Interfaces.Queries.Users;
using Application.Users.Commands;
using Domain.Users;
using LanguageExt;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Tests.Common;

public static class TestExtensions
{
    public static WebApplicationFactory<Program> WithWebHostBuilderMock(this IntegrationTestWebFactory factory)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(defaultScheme: "TestScheme")
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                        "TestScheme", _ => {});
                
                services.RemoveAll<IUserProvisioningService>();
                services.AddScoped<IUserProvisioningService, FakeUserProvisioningService>();
            });
        });
    }
}

public static class TestAuthConstants
{
    public const string Scheme = "TestScheme";
    public const string DefaultClerkId = "user_test_default_clerk_id";
}

public class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
            return Task.FromResult(AuthenticateResult.NoResult());

        var clerkId = Request.Headers.TryGetValue("X-Test-Clerk-Id", out var customId)
            ? customId.ToString()
            : TestAuthConstants.DefaultClerkId;

        var identity = new ClaimsIdentity([new Claim("sub", clerkId)], "TestScheme");
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), "TestScheme");

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

public class FakeUserProvisioningService(
    IUserQueries userQueries,
    ISender sender) : IUserProvisioningService
{
    public async Task<Option<User>> GetOrCreateAsync(string clerkId, CancellationToken cancellationToken)
    {
        var existing = await userQueries.GetByClerkId(clerkId, cancellationToken);
        if (existing.IsSome)
            return existing;

        var command = new CreateUserCommand
        {
            ClerkId = clerkId,
            Username = $"user_{clerkId[..Math.Min(12, clerkId.Length)]}",
            DisplayName = "Test User",
            Email = $"{clerkId}@test.com"
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<Option<User>>(user => user, _ => Option<User>.None);
    }
}