using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Application.Common.Interfaces.Queries.Users;
using Application.Users.Commands;
using Application.Users.Exceptions;
using Domain.Users;
using LanguageExt;
using MediatR;

namespace Api.Modules.Auth;

public class ClerkUserProvisioningService(
    IUserQueries userQueries,
    ISender sender,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<ClerkUserProvisioningService> logger) : IUserProvisioningService
{
    private const string ClerkBackendClientName = "ClerkBackendApi";

    public async Task<Option<User>> GetOrCreateAsync(
        string clerkId,
        CancellationToken cancellationToken)
    {
        var existingUser = await userQueries.GetByClerkId(clerkId, cancellationToken);
        if (existingUser.IsSome)
        {
            return existingUser;
        }

        var existingIncludingDeleted =
            await userQueries.GetByClerkIdWithDeleted(clerkId, cancellationToken);
        if (existingIncludingDeleted.IsSome)
        {
            logger.LogWarning("A soft-deleted local account attempted to authenticate with Clerk.");
            return Option<User>.None;
        }

        var clerkUser = await GetClerkUserAsync(clerkId, cancellationToken);
        if (string.IsNullOrWhiteSpace(clerkUser?.VerifiedPrimaryEmail))
        {
            logger.LogInformation(
                "A Clerk user without a verified primary email cannot be provisioned as a local user.");
            return Option<User>.None;
        }

        return await ProvisionUserAsync(clerkUser, cancellationToken);
    }

    private async Task<ClerkUserProfile?> GetClerkUserAsync(
        string clerkId,
        CancellationToken cancellationToken)
    {
        var secretKey = configuration["Clerk:SecretKey"];
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            throw new InvalidOperationException(
                "Clerk:SecretKey must be configured to provision a local user on first sign-in.");
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"v1/users/{Uri.EscapeDataString(clerkId)}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);

        var client = httpClientFactory.CreateClient(ClerkBackendClientName);
        using var response = await client.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var clerkUser = await response.Content.ReadFromJsonAsync<ClerkUserResponse>(
            cancellationToken: cancellationToken);
        if (clerkUser?.Id is null || !string.Equals(clerkUser.Id, clerkId, StringComparison.Ordinal))
        {
            throw new InvalidDataException("Clerk returned a user that does not match the requested ID.");
        }

        var primaryEmail = clerkUser.EmailAddresses?
            .FirstOrDefault(email => email.Id == clerkUser.PrimaryEmailAddressId);
        var verifiedEmail = string.Equals(
            primaryEmail?.Verification?.Status,
            "verified",
            StringComparison.OrdinalIgnoreCase)
            ? primaryEmail?.EmailAddress
            : null;

        return new ClerkUserProfile(
            clerkUser.Id,
            clerkUser.Username,
            clerkUser.FirstName,
            clerkUser.LastName,
            verifiedEmail);
    }

    private async Task<Option<User>> ProvisionUserAsync(
        ClerkUserProfile clerkUser,
        CancellationToken cancellationToken)
    {
        var username = await GetAvailableUsernameAsync(clerkUser.Username, cancellationToken);
        var displayName = string.Join(
            " ",
            new[] { clerkUser.FirstName, clerkUser.LastName }
                .Where(name => !string.IsNullOrWhiteSpace(name)))
            .Trim();

        var command = new CreateUserCommand
        {
            ClerkId = clerkUser.Id,
            Username = username,
            DisplayName = string.IsNullOrEmpty(displayName)
                ? null
                : displayName[..Math.Min(displayName.Length, 50)],
            Email = clerkUser.VerifiedPrimaryEmail!
        };

        var result = await sender.Send(command, cancellationToken);
        return await result.MatchAsync(
            user => Option<User>.Some(user),
            async exception =>
            {
                var concurrentlyCreatedUser =
                    await userQueries.GetByClerkId(clerkUser.Id, cancellationToken);
                if (concurrentlyCreatedUser.IsSome)
                {
                    return concurrentlyCreatedUser;
                }

                if (exception is UserAlreadyExistsException)
                {
                    var retryCommand = command with
                    {
                        Username = await GetAvailableUsernameAsync(null, cancellationToken)
                    };
                    var retryResult = await sender.Send(retryCommand, cancellationToken);

                    return await retryResult.MatchAsync(
                        user => Option<User>.Some(user),
                        async retryException =>
                        {
                            var userAfterRetry =
                                await userQueries.GetByClerkId(clerkUser.Id, cancellationToken);
                            if (userAfterRetry.IsSome)
                            {
                                return userAfterRetry;
                            }

                            throw new InvalidOperationException(
                                "The local user could not be provisioned from the Clerk account.",
                                retryException);
                        });
                }

                throw new InvalidOperationException(
                    "The local user could not be provisioned from the Clerk account.",
                    exception);
            });
    }

    private async Task<string> GetAvailableUsernameAsync(
        string? preferredUsername,
        CancellationToken cancellationToken)
    {
        var candidate = preferredUsername?.Trim();
        if (candidate is { Length: >= 3 and <= 32 })
        {
            var existingUser = await userQueries.GetByUsername(candidate, cancellationToken);
            if (existingUser.IsNone)
            {
                return candidate;
            }
        }

        return $"user_{Guid.NewGuid().ToString("N")[..12]}";
    }

    private sealed class ClerkUserResponse
    {
        [JsonPropertyName("id")]
        public string? Id { get; init; }

        [JsonPropertyName("username")]
        public string? Username { get; init; }

        [JsonPropertyName("first_name")]
        public string? FirstName { get; init; }

        [JsonPropertyName("last_name")]
        public string? LastName { get; init; }

        [JsonPropertyName("primary_email_address_id")]
        public string? PrimaryEmailAddressId { get; init; }

        [JsonPropertyName("email_addresses")]
        public List<ClerkEmailAddress>? EmailAddresses { get; init; }
    }

    private sealed class ClerkEmailAddress
    {
        [JsonPropertyName("id")]
        public string? Id { get; init; }

        [JsonPropertyName("email_address")]
        public string? EmailAddress { get; init; }

        [JsonPropertyName("verification")]
        public ClerkEmailVerification? Verification { get; init; }
    }

    private sealed class ClerkEmailVerification
    {
        [JsonPropertyName("status")]
        public string? Status { get; init; }
    }

    private sealed record ClerkUserProfile(
        string Id,
        string? Username,
        string? FirstName,
        string? LastName,
        string? VerifiedPrimaryEmail);
}
