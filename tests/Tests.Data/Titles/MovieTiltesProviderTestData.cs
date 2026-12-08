using Application.Genres.Dtos;
using Application.Titles.Dtos;
using Domain.Titles;
using Domain.Titles.Attributes;

namespace Tests.Data.Titles;

public static class MovieTiltesProviderTestData
{
    public static List<TitleMetadata> GetMultipleTitles() =>
    [
        FirstMovieMetadata(),
        SecondMovieMetadata(),
        ThirdMovieMetadata(),
        FourthMovieMetadata(),
    ];

    public static TitleMetadata FirstMovieMetadata() => new(
        Type: TitleType.Movie,
        Provider: "tmdb",
        ExternalId: "1301248",
        OriginalTitle: "2 Aile Arasinda",
        Overview:
        "Two families who first crossed paths amid the chaos of a wedding years ago find themselves caught up in chaos once again.",
        Poster: new TitlePosterMetadata(
            OriginalFilename: "IBJ6cot7bAAsq1TTnJmKMDffBT",
            Url: "https://image.tmdb.org/t/p/original/IBJ6cot7bAAsq1TTnJmKMDffBT.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: TitleRating.R,
        OriginalLanguage: "tr",
        ExternalScore: 8f,
        ExternalScoreCount: 5,
        ReleaseDate: DateTime.Parse("2026-12-03").ToUniversalTime(),
        Episodes: null,
        MediaType: null
    );

    public static TitleMetadata SecondMovieMetadata() => new(
        Type: TitleType.Movie,
        Provider: "tmdb",
        ExternalId: "1003596",
        OriginalTitle: "Avengers: Doomsday",
        Overview:
        "Beloved heroes from three distinct universes are set on a deadly collision course and face an existential threat unlike anything they've ever encountered.",
        Poster: new TitlePosterMetadata(
            OriginalFilename: "jzPwsojjFStf5lR5Nm07w2hH56G",
            Url: "https://image.tmdb.org/t/p/original/jzPwsojjFStf5lR5Nm07w2hH56G.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: TitleRating.PG13,
        OriginalLanguage: "en",
        ExternalScore: null,
        ExternalScoreCount: null,
        ReleaseDate: DateTime.Parse("2026-12-16").ToUniversalTime(),
        Episodes: null,
        MediaType: null
    );

    public static TitleMetadata ThirdMovieMetadata() => new(
        Type: TitleType.Movie,
        Provider: "tmdb",
        ExternalId: "969681",
        OriginalTitle: "Spider-Man: Brand New Day",
        Overview: "Fighting crime full-time as Spider-Man in a world that doesn't remember him—and the pressure of seeing his old friends move on without him—sparks a change in Peter Parker he may not have the power to control. But that transformation might also be the only thing that can stop a shocking new threat to the city and those he loves - a powerful villain no one can even see.",
        Poster: new TitlePosterMetadata(
            OriginalFilename: "bjiS5ipwxb9JFy3XRRN4OAilSeX",
            Url: "https://image.tmdb.org/t/p/original/bjiS5ipwxb9JFy3XRRN4OAilSeX.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: TitleRating.NR,
        OriginalLanguage: "en",
        ExternalScore: 8.435f,
        ExternalScoreCount: 7416,
        ReleaseDate: DateTime.Parse("2026-07-29").ToUniversalTime(),
        Episodes: null,
        MediaType: null
    );

    public static TitleMetadata FourthMovieMetadata() => new(
        Type: TitleType.Movie,
        Provider: "tmdb",
        ExternalId: "1300968",
        OriginalTitle: "The Hunger Games: Sunrise on the Reaping",
        Overview: "Return to the world of Panem 24 years before Katniss Everdeen volunteers in her sister's place, commencing on the morning of the reaping of the 50th Hunger Games, also known as the Second Quarter Quell.",
        Poster: new TitlePosterMetadata(
            OriginalFilename: "5ffVOGY3x3Sn3jovzvycJeizpks",
            Url: "https://image.tmdb.org/t/p/original/5ffVOGY3x3Sn3jovzvycJeizpks.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: TitleRating.NR,
        OriginalLanguage: "en",
        ExternalScore: 7.633f,
        ExternalScoreCount: 628,
        ReleaseDate: DateTime.Parse("2026-11-18").ToUniversalTime(),
        Episodes: null,
        MediaType: null
    );

    public static List<TitleDetailsMetadata> GetMultipleTitlesDetails() =>
    [
        FirstMovieDetailsMetadata(),
        SecondMovieDetailsMetadata(),
    ];

    public static TitleDetailsMetadata FirstMovieDetailsMetadata() => new(
        Type: TitleType.Movie,
        Provider: "tmdb",
        ExternalId: "1301248",
        OriginalTitle: "2 Aile Arasinda",
        Overview:
        "Two families who first crossed paths amid the chaos of a wedding years ago find themselves caught up in chaos once again.",
        Poster: new TitlePosterMetadata(
            OriginalFilename: "IBJ6cot7bAAsq1TTnJmKMDffBT",
            Url: "https://image.tmdb.org/t/p/original/IBJ6cot7bAAsq1TTnJmKMDffBT.jpg"),
        TitleReleaseStatus: TitleReleaseStatus.Finished,
        FetchedAt: DateTime.UtcNow,
        Rating: TitleRating.R,
        BackdropImageUrl: "https://image.tmdb.org/t/p/original/5WKLqciaXe14emAGZR8WESRQIr7.jpg",
        OriginalLanguage: "tr",
        ExternalScore: 8f,
        ExternalScoreCount: 5,
        ReleaseDate: DateTime.Parse("2026-12-03").ToUniversalTime(),
        ExternalPopularity: 367.4944m,
        Runtime: 137,
        Episodes: null,
        MediaType: null,
        AverageRuntime: null,
        Aired: null,
        Broadcast: null,
        AlternativeLinks:
        [
            LinkData.New("IMDb", "https://www.imdb.com/title/tt43350807/")
        ],
        SocialLinks:
        [
            LinkData.New("Official Site", "https://www.bkm.com.tr/")
        ],
        StreamingLinks: null,
        Relations: null,
        Genres:
        [
            new GenreMetadata("35", "tmdb", "Comedy")
        ]
    );

    public static TitleDetailsMetadata SecondMovieDetailsMetadata() => new(
        Type: TitleType.Movie,
        Provider: "tmdb",
        ExternalId: "1003596",
        OriginalTitle: "Avengers: Doomsday",
        Overview:
        "Beloved heroes from three distinct universes are set on a deadly collision course and face an existential threat unlike anything they've ever encountered.",
        Poster: new TitlePosterMetadata(
            OriginalFilename: "jzPwsojjFStf5lR5Nm07w2hH56G",
            Url: "https://image.tmdb.org/t/p/original/jzPwsojjFStf5lR5Nm07w2hH56G.jpg"),
        TitleReleaseStatus: TitleReleaseStatus.NotYetReleased,
        FetchedAt: DateTime.UtcNow,
        Rating: TitleRating.PG13,
        BackdropImageUrl: "https://image.tmdb.org/t/p/original/4NxnrRmI7goXMsRASwSegf50MC8.jpg",
        OriginalLanguage: "en",
        ExternalScore: 0f,
        ExternalScoreCount: 0,
        ReleaseDate: DateTime.Parse("2026-12-16").ToUniversalTime(),
        ExternalPopularity: 314.5889m,
        Runtime: 152,
        Episodes: null,
        MediaType: null,
        AverageRuntime: null,
        Aired: null,
        Broadcast: null,
        AlternativeLinks:
        [
            LinkData.New("IMDb", "https://www.imdb.com/title/tt21357150/")
        ],
        SocialLinks:
        [
            LinkData.New("Official Site", "https://movies.disney.com/avengers-doomsday")
        ],
        StreamingLinks: null,
        Relations: null,
        Genres:
        [
            new GenreMetadata("878", "tmdb", "Science Fiction"),
            new GenreMetadata("28", "tmdb", "Action"),
            new GenreMetadata("12", "tmdb", "Adventure")
        ]
    );
}