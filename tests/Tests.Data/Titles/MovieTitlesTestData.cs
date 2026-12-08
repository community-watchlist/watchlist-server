using Domain.Titles;
using Domain.Titles.Attributes;

namespace Tests.Data.Titles;

public static class MovieTitlesTestData
{
    public static Title FirstTestMovie() => Title.New(
        id: TitleId.New(),
        type: TitleType.Movie,
        provider: "tmdb",
        externalId: "1301248",
        originalTitle: "2 Aile Arasinda",
        overview: "Two families who first crossed paths amid the chaos of a wedding years ago find themselves caught up in chaos once again.",
        titleReleaseStatus: TitleReleaseStatus.Finished,
        fetchedAt: DateTime.UtcNow,
        attributes: TitleAttributes.New(
            rating: TitleRating.R,
            backdropImageUrl: "https://image.tmdb.org/t/p/original/5WKLqciaXe14emAGZR8WESRQIr7.jpg",
            originalLanguage: "tr",
            externalScore: 8f,
            externalScoreCount: 5,
            releaseDate: DateTime.Parse("2026-12-03").ToUniversalTime(),
            externalPopularity: 367.4944m,
            runtime: 137,
            episodes: null,
            mediaType: null,
            averageRuntime: null,
            aired: null,
            broadcast: null,
            alternativeLinks:
            [
                LinkData.New("IMDb", "https://www.imdb.com/title/tt43350807/")
            ],
            socialLinks: null,
            streamingLinks: null,
            relations: null
        )
    );
    
    public static Title SecondTestMovie() => Title.New(
        id: TitleId.New(),
        type: TitleType.Movie,
        provider: "tmdb",
        externalId: "1003596",
        originalTitle: "Avengers: Doomsday",
        overview: "Beloved heroes from three distinct universes are set on a deadly collision course and face an existential threat unlike anything they've ever encountered.",
        titleReleaseStatus: TitleReleaseStatus.NotYetReleased,
        fetchedAt: DateTime.UtcNow,
        attributes: TitleAttributes.New(
            rating: TitleRating.PG13, 
            backdropImageUrl: "https://image.tmdb.org/t/p/original/4NxnrRmI7goXMsRASwSegf50MC8.jpg",
            originalLanguage: "en",
            externalScore: null,
            externalScoreCount: null,
            releaseDate: DateTime.Parse("2026-12-16").ToUniversalTime(),
            externalPopularity: 314.5889m,
            runtime: 152,
            episodes: null,
            mediaType: null,
            averageRuntime: null,
            aired: null,
            broadcast: null,
            alternativeLinks:
            [
                LinkData.New("IMDb", "https://www.imdb.com/title/tt21357150/")
            ],
            socialLinks:
            [
                LinkData.New("Official Site", "https://movies.disney.com/avengers-doomsday")
            ],
            streamingLinks: null,
            relations: null
        )
    );
}