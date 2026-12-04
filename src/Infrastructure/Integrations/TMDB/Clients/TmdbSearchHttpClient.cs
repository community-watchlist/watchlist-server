using System.Net.Http.Json;
using Infrastructure.Integrations.TMDB.Models.Responses;

namespace Infrastructure.Integrations.TMDB.Clients;

public class TmdbSearchHttpClient(HttpClient httpClient)
{
    public async Task<MovieApiResponseMeta?> SearchMovie(string query, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"/movie?query={query}", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
        
        return response.Content.ReadFromJsonAsync<MovieApiResponseMeta>(cancellationToken).Result;
    }
}