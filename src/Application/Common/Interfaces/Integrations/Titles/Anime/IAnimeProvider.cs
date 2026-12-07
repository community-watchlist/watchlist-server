using Application.Common.Exceptions;
using Application.Episodes.Dtos;
using Application.Titles.Dtos;
using LanguageExt;

namespace Application.Common.Interfaces.Integrations.Titles.Anime;

public interface IAnimeProvider
{
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetCurrentSeason(CancellationToken cancellationToken);
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetAnimeBySeason(string year, string season, CancellationToken cancellationToken);  
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetTopRated(CancellationToken cancellationToken);
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetUpcomingSeason(CancellationToken cancellationToken);
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetBySearch(string query, CancellationToken cancellationToken);
    Task<Either<ProviderException, TitleDetailsMetadata>> GetAnimeById(string animeId, string provider, CancellationToken cancellationToken);
    
    Task<Either<ProviderException, IReadOnlyList<EpisodeMetadata>>> GetEpisodesByAnimeId(string animeId, string provider, CancellationToken cancellationToken);
    Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeByPosition(string animeId, string position, string provider, CancellationToken cancellationToken);
    Task<Either<ProviderException, EpisodeMetadata>> GetEpisodeById(string episodeId, string provider, CancellationToken cancellationToken);
}