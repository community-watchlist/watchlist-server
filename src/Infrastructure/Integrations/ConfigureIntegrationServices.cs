using System.Threading.RateLimiting;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Integrations.Titles.Movies;
using Infrastructure.Integrations.Common.RateLimiting;
using Infrastructure.Integrations.Jikan;
using Infrastructure.Integrations.Jikan.Clients;
using Infrastructure.Integrations.TMDB;
using Infrastructure.Integrations.TMDB.Clients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Integrations;

public static class ConfigureIntegrationServices
{
    public static void AddIntegrationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddJikanHttpClients(configuration);
        services.AddTmdbHttpClients(configuration);
        services.AddProviders();
    }

    private static void AddProviders(this IServiceCollection services)
    {
        services.AddScoped<JikanAnimeProvider>();
        services.AddScoped<IAnimeProvider>(provider => provider.GetRequiredService<JikanAnimeProvider>());
        
        services.AddScoped<TmdbMovieProvider>();
        services.AddScoped<IMovieProvider>(provider => provider.GetRequiredService<TmdbMovieProvider>());
    }
    
    private static void AddJikanHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddKeyedSingleton<RateLimiter>("JikanBurst",
            (_, _) => new TokenBucketRateLimiter(
                new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 27,
                    TokensPerPeriod = 27,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                    AutoReplenishment = true,
                    QueueLimit = 100,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                }));
        
        services.AddKeyedSingleton<RateLimiter>("JikanSustained",
            (_, _) => new TokenBucketRateLimiter(
                new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 54,
                    TokensPerPeriod = 54,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(60),
                    AutoReplenishment = true,
                    QueueLimit = 100,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                }));

        services.AddHttpClient<JikanAnimeHttpClient>(httpClient =>
            {
                var baseUrl = configuration.GetSection("Integrations:JikanApi:BaseLink").Value;

                httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/anime/");
            })
            .AddHttpMessageHandler(x => new RateLimitedHandler(
                x.GetRequiredKeyedService<RateLimiter>("JikanBurst")))
            .AddHttpMessageHandler(x => new RateLimitedHandler(
                x.GetRequiredKeyedService<RateLimiter>("JikanSustained")));

        services.AddHttpClient<JikanSeasonsHttpClient>(httpClient =>
            {
                var baseUrl = configuration.GetSection("Integrations:JikanApi:BaseLink").Value;

                httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/seasons/");
            })
            .AddHttpMessageHandler(x => new RateLimitedHandler(
                x.GetRequiredKeyedService<RateLimiter>("JikanBurst")))
            .AddHttpMessageHandler(x => new RateLimitedHandler(
                x.GetRequiredKeyedService<RateLimiter>("JikanSustained")));

        services.AddHttpClient<JikanTopHttpClient>(httpClient =>
            {
                var baseUrl = configuration.GetSection("Integrations:JikanApi:BaseLink").Value;

                httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/top/");
            })
            .AddHttpMessageHandler(x => new RateLimitedHandler(
                x.GetRequiredKeyedService<RateLimiter>("JikanBurst")))
            .AddHttpMessageHandler(x => new RateLimitedHandler(
                x.GetRequiredKeyedService<RateLimiter>("JikanSustained")));
    }

    private static void AddTmdbHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddKeyedSingleton<RateLimiter>("TmdbSustained",
            (_, _) => new TokenBucketRateLimiter(
                new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 36,
                    TokensPerPeriod = 36,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                    AutoReplenishment = true,
                    QueueLimit = 100,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                }));
        
        services.AddHttpClient<TmdbSearchHttpClient>(httpClient =>
        {
            var baseUrl = configuration.GetSection("Integrations:TmdbApi:BaseLink").Value;
            var bearerToken = new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                configuration.GetSection("Integrations:TmdbApi:AccessToken").Value);
            
            httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/search/");
            httpClient.DefaultRequestHeaders.Authorization = bearerToken;
        });
        services.AddHttpClient<TmdbMovieHttpClient>(httpClient =>
        {
            var baseUrl = configuration.GetSection("Integrations:TmdbApi:BaseLink").Value;
            var bearerToken = new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                configuration.GetSection("Integrations:TmdbApi:AccessToken").Value);
            
            httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/movie/");
            httpClient.DefaultRequestHeaders.Authorization = bearerToken;
        });
    }
}