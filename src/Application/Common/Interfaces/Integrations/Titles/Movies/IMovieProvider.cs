using Application.Titles.Dtos;
using LanguageExt;

namespace Application.Common.Interfaces.Integrations.Titles.Movies;

public interface IMovieProvider
{
    Task<IReadOnlyList<TitleMetadata>> GetPopular(CancellationToken cancellationToken);
    Task<IReadOnlyList<TitleMetadata>> GetTopRated(CancellationToken cancellationToken);
    Task<IReadOnlyList<TitleMetadata>> GetUpcoming(CancellationToken cancellationToken);
    Task<IReadOnlyList<TitleMetadata>> GetBySearch(string query, CancellationToken cancellationToken);
    Task<Option<TitleDetailsMetadata>> GetMovieById(string movieId, string provider, CancellationToken cancellationToken);
}