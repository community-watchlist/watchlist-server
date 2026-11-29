using System.Threading.RateLimiting;

namespace Infrastructure.Integrations.Common.RateLimiting;

public class RateLimitedHandler(RateLimiter rateLimiter) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using var lease = await rateLimiter.AcquireAsync(1, cancellationToken);

        if (!lease.IsAcquired)
        {
            throw new InvalidOperationException("Rate limit exceeded!");
        }
        
        return await base.SendAsync(request, cancellationToken);
    }
}