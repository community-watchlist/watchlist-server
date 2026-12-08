using Application.Common.Exceptions;
using Application.Common.Interfaces.Integrations.Titles.Movies;
using Application.Titles.Dtos;
using LanguageExt;
using Tests.Data.Titles;

namespace Tests.Common.Fakes;

public class FakeMovieProvider : IMovieProvider
{
    public const string Provider = "tmdb";
    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetPopular(CancellationToken cancellationToken)
    {
        return MovieTiltesProviderTestData.GetMultipleTitles();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetTopRated(CancellationToken cancellationToken)
    {
        return MovieTiltesProviderTestData.GetMultipleTitles();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetUpcoming(CancellationToken cancellationToken)
    {
        return MovieTiltesProviderTestData.GetMultipleTitles();
    }

    public async Task<Either<ProviderException, IReadOnlyList<TitleMetadata>>> GetBySearch(string query, CancellationToken cancellationToken)
    {
        return MovieTiltesProviderTestData.GetMultipleTitles();
    }

    public async Task<Either<ProviderException, TitleDetailsMetadata>> GetMovieById(string movieId, string provider, CancellationToken cancellationToken)
    {
        if (provider != Provider) return new ProviderNotSupportedException(Provider, provider);
        
        var result = MovieTiltesProviderTestData.GetMultipleTitlesDetails()
            .FirstOrDefault(x => x.ExternalId == movieId);
        
        if (result == null)
            return new ProviderReturnedNoDataException(provider);
        return result;
    }
}