using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Episodes.Dtos;
using Application.Titles.Dtos;
using Infrastructure.Integrations.Jikan.Clients;
using Infrastructure.Integrations.Jikan.Models.Responses;
using LanguageExt;

namespace Infrastructure.Integrations.Jikan;

public class JikanAnimeProvider(
    JikanAnimeHttpClient animeHttpClient,
    JikanSeasonsHttpClient seasonsHttpClient,
    JikanTopHttpClient topHttpClient)
    : IAnimeProvider
{
    private const int QueryLimit = 20;
    private const string Provider = "jikan-edge";
    
    
    public async Task<IReadOnlyList<TitleMetadata>> GetCurrentSeason(CancellationToken cancellationToken)
    {
        var response = await seasonsHttpClient.GetCurrentSeason(cancellationToken);
        
        if (response == null)
            return [];
        
        return response.Data.Select(AnimeSeasonApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<IReadOnlyList<TitleMetadata>> GetAnimeBySeason(string year, string season, CancellationToken cancellationToken)
    {
        var response = await seasonsHttpClient.GetAnimeBySeason(year, season, cancellationToken);
        
        if (response == null)
            return [];
        
        return response.Data.Select(AnimeSeasonApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<IReadOnlyList<TitleMetadata>> GetTopRated(CancellationToken cancellationToken)
    {
        var response = await topHttpClient.GetTopRated(cancellationToken);
        
        if (response == null)
            return [];
        
        return response.Data.Select(AnimeTopApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<IReadOnlyList<TitleMetadata>> GetUpcomingSeason(CancellationToken cancellationToken)
    {
        var response = await seasonsHttpClient.GetUpcomingSeason(cancellationToken);
        
        if (response == null)
            return [];
        
        return response.Data.Select(AnimeSeasonApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<IReadOnlyList<TitleMetadata>> GetBySearch(string query, CancellationToken cancellationToken)
    {
        var response = await animeHttpClient.GetBySearch(query, cancellationToken);
        
        if (response == null)
            return [];
        
        return response.Data.Select(AnimeSearchApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<Option<TitleDetailsMetadata>> GetAnimeById(string animeId, string provider, CancellationToken cancellationToken)
    {
        VerifyProvider(provider);
        var response = await animeHttpClient.GetAnimeById(animeId, cancellationToken);

        if (response == null)
            return null;

        return AnimeDetailsApiResponseData.ToMetadata(response.Data);
    }

    public async Task<IReadOnlyList<EpisodeMetadata>> GetEpisodesByAnimeId(string animeId, string provider, CancellationToken cancellationToken)
    {
        VerifyProvider(provider);
        var response = await animeHttpClient.GetEpisodesByAnimeId(animeId, cancellationToken);

        if (response == null)
            return [];

        return response.Data.Select(x => EpisodeApiResponseData.ToMetadata(x, animeId)).ToList();
    }

    public async Task<Option<EpisodeMetadata>> GetEpisodeByPosition(string animeId, string position, string provider, CancellationToken cancellationToken)
    {
        VerifyProvider(provider);
        var response = await animeHttpClient.GetEpisodesByAnimeIdAndPosition(animeId, position, cancellationToken);

        if (response == null)
            return null;

        return EpisodeDetailsApiResponseData.ToMetadata(response.Data);
    }

    public async Task<Option<EpisodeMetadata>> GetEpisodeById(string episodeId, string provider, CancellationToken cancellationToken)
    {
        // As episodeId from that provider is encoded like ANIMEID@POSITION
        var parameters = episodeId.Split('@');

        return await GetEpisodeByPosition(parameters[0], parameters[1], provider, cancellationToken);
    }

    private void VerifyProvider(string provider)
    {
        if (provider != Provider)
        { // TODO: add custom exception
            throw new NotImplementedException($"Provider {provider} is not supported!");
        } 
    }
}