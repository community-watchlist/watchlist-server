using Application.Common.Interfaces.Integrations.Titles.Movies;
using Application.Titles.Dtos;
using Domain.Titles.Attributes;
using Infrastructure.Integrations.TMDB.Clients;
using Infrastructure.Integrations.TMDB.Models.Responses;
using LanguageExt;

namespace Infrastructure.Integrations.TMDB;

public class TmdbMovieProvider(TmdbMovieHttpClient movieHttpClient, TmdbSearchHttpClient searchHttpClient)
    : IMovieProvider
{
    private const int QueryLimit = 20;
    private const string Provider = "tmdb";
    
    public async Task<IReadOnlyList<TitleMetadata>> GetPopular(CancellationToken cancellationToken)
    {
        var response = await movieHttpClient.GetPopular(cancellationToken);
        
        if (response == null)
            return [];

        var results = new List<TitleMetadata>();
        foreach (var item in response.Results.Take(QueryLimit))
        {
            var ratingResponse = await movieHttpClient.GetReleaseDatesById(item.Id.ToString(), cancellationToken);
            var rating = ratingResponse == null 
                ? TitleRating.NR 
                : ReleaseDatesApiResponseMeta.GetUSTitleRating(ratingResponse);
            results.Add(MovieApiResponseData.ToMetadata(item, rating));
        }

        return results;
    }

    public async Task<IReadOnlyList<TitleMetadata>> GetTopRated(CancellationToken cancellationToken)
    {
        var response = await movieHttpClient.GetTopRated(cancellationToken);
        
        if (response == null)
            return [];

        var results = new List<TitleMetadata>();
        foreach (var item in response.Results.Take(QueryLimit))
        {
            var ratingResponse = await movieHttpClient.GetReleaseDatesById(item.Id.ToString(), cancellationToken);
            var rating = ratingResponse == null 
                ? TitleRating.NR 
                : ReleaseDatesApiResponseMeta.GetUSTitleRating(ratingResponse);
            results.Add(MovieApiResponseData.ToMetadata(item, rating));
        }

        return results;
    }

    public async Task<IReadOnlyList<TitleMetadata>> GetUpcoming(CancellationToken cancellationToken)
    {
        var response = await movieHttpClient.GetUpcoming(cancellationToken);
        
        if (response == null)
            return [];

        var results = new List<TitleMetadata>();
        foreach (var item in response.Results.Take(QueryLimit))
        {
            var ratingResponse = await movieHttpClient.GetReleaseDatesById(item.Id.ToString(), cancellationToken);
            var rating = ratingResponse == null 
                ? TitleRating.NR 
                : ReleaseDatesApiResponseMeta.GetUSTitleRating(ratingResponse);
            results.Add(MovieApiResponseData.ToMetadata(item, rating));
        }

        return results;
    }

    public async Task<IReadOnlyList<TitleMetadata>> GetBySearch(string query, CancellationToken cancellationToken)
    {
        var response = await searchHttpClient.SearchMovie(query, cancellationToken);
        
        if (response == null)
            return [];

        var results = new List<TitleMetadata>();
        foreach (var item in response.Results.Take(QueryLimit))
        {
            var ratingResponse = await movieHttpClient.GetReleaseDatesById(item.Id.ToString(), cancellationToken);
            var rating = ratingResponse == null 
                ? TitleRating.NR 
                : ReleaseDatesApiResponseMeta.GetUSTitleRating(ratingResponse);
            results.Add(MovieApiResponseData.ToMetadata(item, rating));
        }

        return results;
    }

    public async Task<Option<TitleDetailsMetadata>> GetMovieById(string movieId, string provider, CancellationToken cancellationToken)
    {
        VerifyProvider(provider);
        var response = await movieHttpClient.GetById(movieId, cancellationToken);
        
        if (response == null)
            return [];
        
        var ratingResponse = await movieHttpClient.GetReleaseDatesById(movieId, cancellationToken);
        var rating = ratingResponse == null 
            ? TitleRating.NR 
            : ReleaseDatesApiResponseMeta.GetUSTitleRating(ratingResponse);
        var relationsResponse = await movieHttpClient.GetRecommendationsById(movieId, cancellationToken);
        var relations = relationsResponse?.Results
            .Select(MovieApiResponseData.ToTitleRelation).ToList() ?? null;
        
        return MovieDetailsApiResponseData.ToMetadata(response, rating, relations);
        
    }
    
    private void VerifyProvider(string provider)
    {
        if (provider != Provider)
        { // TODO: add custom exception
            throw new NotImplementedException($"Provider {provider} is not supported!");
        } 
    }
}