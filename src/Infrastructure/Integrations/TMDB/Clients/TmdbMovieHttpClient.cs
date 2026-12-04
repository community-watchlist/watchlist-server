using System.Net.Http.Json;
using Infrastructure.Integrations.TMDB.Models.Responses;

namespace Infrastructure.Integrations.TMDB.Clients;

public class TmdbMovieHttpClient(HttpClient httpClient)
{
    public async Task<MovieApiResponseMeta?> GetPopular(CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync("/popular", cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        
        return response.Content.ReadFromJsonAsync<MovieApiResponseMeta>(cancellationToken).Result;
    }
    
    public async Task<MovieApiResponseMeta?> GetTopRated(CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync("/top_rated", cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        
        return response.Content.ReadFromJsonAsync<MovieApiResponseMeta>(cancellationToken).Result;
    }
    
    public async Task<MovieApiResponseMeta?> GetUpcoming(CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync("/upcoming", cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        
        return response.Content.ReadFromJsonAsync<MovieApiResponseMeta>(cancellationToken).Result;
    }

    public async Task<ReleaseDatesApiResponseMeta?> GetReleaseDatesById(string id, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"/{id}/release_dates", cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        
        return response.Content.ReadFromJsonAsync<ReleaseDatesApiResponseMeta>(cancellationToken).Result;
    }
    
    public async Task<MovieApiResponseMeta?> GetRecommendationsById(string id, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"/{id}/recommendations", cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        
        return response.Content.ReadFromJsonAsync<MovieApiResponseMeta>(cancellationToken).Result;
    }
    
    public async Task<MovieDetailsApiResponseData?> GetById(string id, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"/{id}", cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        
        return response.Content.ReadFromJsonAsync<MovieDetailsApiResponseData>(cancellationToken).Result;
    }
}