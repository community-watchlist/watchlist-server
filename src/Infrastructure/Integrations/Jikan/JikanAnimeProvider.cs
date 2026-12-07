using Application.Common.Exceptions;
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
    
    
    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetCurrentSeason(CancellationToken cancellationToken)
    {
        var response = await seasonsHttpClient.GetCurrentSeason(cancellationToken);
        
        if (response == null)
            return new ProviderReturnedNoDataException(Provider);
        
        return response.Data.Select(AnimeSeasonApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetAnimeBySeason(string year, string season, CancellationToken cancellationToken)
    {
        var response = await seasonsHttpClient.GetAnimeBySeason(year, season, cancellationToken);
        
        if (response == null)
            return new ProviderReturnedNoDataException(Provider);
        
        return response.Data.Select(AnimeSeasonApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetTopRated(CancellationToken cancellationToken)
    {
        var response = await topHttpClient.GetTopRated(cancellationToken);
        
        if (response == null)
            return new ProviderReturnedNoDataException(Provider);
        
        return response.Data.Select(AnimeTopApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetUpcomingSeason(CancellationToken cancellationToken)
    {
        var response = await seasonsHttpClient.GetUpcomingSeason(cancellationToken);
        
        if (response == null)
            return new ProviderReturnedNoDataException(Provider);
        
        return response.Data.Select(AnimeSeasonApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetBySearch(string query, CancellationToken cancellationToken)
    {
        var response = await animeHttpClient.GetBySearch(query, cancellationToken);
        
        if (response == null)
            return new ProviderReturnedNoDataException(Provider);
        
        return response.Data.Select(AnimeSearchApiResponseData.ToMetadata).Take(QueryLimit).ToList();
    }

    public async Task<Either<ProviderException, TitleDetailsMetadata>> GetAnimeById(string animeId, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);
        var response = await animeHttpClient.GetAnimeById(animeId, cancellationToken);

        if (response == null)
            return new ProviderReturnedNoDataException(Provider);

        return AnimeDetailsApiResponseData.ToMetadata(response.Data);
    }

    public async Task<Either<ProviderException, IReadOnlyList<EpisodeMetadata>>> GetEpisodesByAnimeId(string animeId, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);
        var response = await animeHttpClient.GetEpisodesByAnimeId(animeId, cancellationToken);

        if (response == null)
            return new ProviderReturnedNoDataException(Provider);

        return response.Data.Select(x => EpisodeApiResponseData.ToMetadata(x, animeId)).ToList();
    }

    public async Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeByPosition(string animeId, string position, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);
        var response = await animeHttpClient.GetEpisodesByAnimeIdAndPosition(animeId, position, cancellationToken);

        if (response == null)
            return new ProviderReturnedNoDataException(Provider);

        return EpisodeDetailsApiResponseData.ToMetadata(response.Data);
    }

    public async Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeById(string episodeId, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);
        
        // As episodeId from that provider is encoded like ANIMEID@POSITION
        if (!episodeId.Contains('@')) return new ProviderReturnedNoDataException(provider);
        var parameters = episodeId.Split('@');

        return await GetEpisodeByPosition(parameters[0], parameters[1], provider, cancellationToken);
    }
}