using Application.Common.Exceptions;
using Application.Titles.Dtos;
using LanguageExt;

namespace Application.Common.Interfaces.Integrations.Titles.Movies;

public interface IMovieProvider
{
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetPopular(CancellationToken cancellationToken);
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetTopRated(CancellationToken cancellationToken);
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetUpcoming(CancellationToken cancellationToken);
    Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetBySearch(string query, CancellationToken cancellationToken);
    Task<Either<ProviderException, TitleDetailsMetadata>> GetMovieById(string movieId, string provider, CancellationToken cancellationToken);
}