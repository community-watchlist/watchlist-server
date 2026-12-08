using Application.Common.Exceptions;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Episodes.Dtos;
using Application.Titles.Dtos;
using LanguageExt;
using Tests.Data.Titles;

namespace Tests.Common.Fakes;

public class FakeAnimeProvider : IAnimeProvider
{
    public const string Provider = "jikan-edge";
    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetCurrentSeason(CancellationToken cancellationToken)
    {
        return AnimeTitlesProviderTestData.GetMultiple();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetAnimeBySeason(string year, string season, CancellationToken cancellationToken)
    {
        return AnimeTitlesProviderTestData.GetMultiple();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetTopRated(CancellationToken cancellationToken)
    {
        return AnimeTitlesProviderTestData.GetMultiple();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetUpcomingSeason(CancellationToken cancellationToken)
    {
        return AnimeTitlesProviderTestData.GetMultiple();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetBySearch(string query, CancellationToken cancellationToken)
    {
        return AnimeTitlesProviderTestData.GetMultiple();
    }

    public async Task<Either<ProviderException, TitleDetailsMetadata>> GetAnimeById(string animeId, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);

        var result = AnimeTitlesProviderTestData.GetMultipleDetails()
            .FirstOrDefault(x => x.ExternalId == animeId);
        
        if (result == null)
            return new ProviderReturnedNoDataException(provider);
        return result;
    }

    public async Task<Either<ProviderException, IReadOnlyList<EpisodeMetadata>>> GetEpisodesByAnimeId(string animeId, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);
        
        return AnimeEpisodesProviderTestData.GetMultipleEpisodes()
            .Where(x => x.ExternalId.StartsWith(animeId))
            .ToList();
    }

    public async Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeByPosition(string animeId, string position, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);

        var result = AnimeEpisodesProviderTestData.GetMultipleEpisodes()
            .FirstOrDefault(x => x.ExternalId == $"{animeId}@{position}");
        
        if (result == null)
            return new ProviderReturnedNoDataException(provider);
        return result;
    }

    public async Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeById(string episodeId, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);
        
        var result = AnimeEpisodesProviderTestData.GetMultipleEpisodes()
            .FirstOrDefault(x => x.ExternalId == episodeId);
        
        if (result == null)
            return new ProviderReturnedNoDataException(provider);
        return result;
    }
}