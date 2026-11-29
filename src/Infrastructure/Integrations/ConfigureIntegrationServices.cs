using Infrastructure.Integrations.Jikan.Clients;
using Infrastructure.Integrations.TMDB.Clients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Integrations;

public static class ConfigureIntegrationServices
{
    public static void AddIntegrationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClients(configuration);
    }

    private static void AddHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<JikanAnimeHttpClient>(httpClient =>
        {
            var baseUrl = configuration.GetSection("Integrations:JikanApi:BaseUrl").Value;
            
            httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/anime/");
        });
        services.AddHttpClient<JikanSeasonsHttpClient>(httpClient =>
        {
            var baseUrl = configuration.GetSection("Integrations:JikanApi:BaseUrl").Value;
            
            httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/seasons/");
        });
        services.AddHttpClient<JikanTopHttpClient>(httpClient =>
        {
            var baseUrl = configuration.GetSection("Integrations:JikanApi:BaseUrl").Value;
            
            httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/top/");
        });
        
        services.AddHttpClient<TmdbSearchHttpClient>(httpClient =>
        {
            var baseUrl = configuration.GetSection("Integrations:TmdbApi:BaseUrl").Value;
            
            httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/search/");
        });
        services.AddHttpClient<TmdbMovieHttpClient>(httpClient =>
        {
            var baseUrl = configuration.GetSection("Integrations:TmdbApi:BaseUrl").Value;
            
            httpClient.BaseAddress = new Uri($"{baseUrl!.TrimEnd('/')}/movie/");
        });
    }
}