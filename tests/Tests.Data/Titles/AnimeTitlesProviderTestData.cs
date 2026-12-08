using Application.Genres.Dtos;
using Application.Titles.Dtos;
using Domain.Common;
using Domain.Titles;
using Domain.Titles.Attributes;

namespace Tests.Data.Titles;

public static class AnimeTitlesProviderTestData
{
    public static List<TitleMetadata> GetMultiple() =>
    [
        FirstAnimeMetadata(),
        SecondAnimeMetadata(),
        ThirdAnimeMetadata(),
        FourthAnimeMetadata(),
    ];
    
    public static TitleMetadata FirstAnimeMetadata() => new(
        Type: TitleType.Anime,
        Provider: "jikan-edge",
        ExternalId: "61987",
        OriginalTitle: "Kusuriya no Hitorigoto 3rd Season",
        Overview: null,
        Poster: new TitlePosterMetadata(
            OriginalFilename: "160277",
            Url: "https://cdn.myanimelist.net/images/anime/1028/160277.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: null,
        OriginalLanguage: null,
        ExternalScore: 8.59f,
        ExternalScoreCount: 245038,
        ReleaseDate: DateTime.ParseExact("20261002", "yyyyMMdd", null).ToUniversalTime(),
        Episodes: 12,
        MediaType: "TV"
    );

    public static TitleMetadata SecondAnimeMetadata() => new(
        Type: TitleType.Anime,
        Provider: "jikan-edge",
        ExternalId: "61967",
        OriginalTitle: "Black Clover 2nd Season",
        Overview: null,
        Poster: new TitlePosterMetadata(
            OriginalFilename: "160133",
            Url: "https://cdn.myanimelist.net/images/anime/1857/160133.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: null,
        OriginalLanguage: null,
        ExternalScore: 8.89f,
        ExternalScoreCount: 190809,
        ReleaseDate: DateTime.ParseExact("20261003", "yyyyMMdd", null).ToUniversalTime(),
        Episodes: null,
        MediaType: "TV"
    );

    public static TitleMetadata ThirdAnimeMetadata() => new(
        Type: TitleType.Anime,
        Provider: "jikan-edge",
        ExternalId: "53913",
        OriginalTitle: "Tensei shitara Ken deshita II",
        Overview: null,
        Poster: new TitlePosterMetadata(
            OriginalFilename: "160874",
            Url: "https://cdn.myanimelist.net/images/anime/1725/160874.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: null,
        OriginalLanguage: null,
        ExternalScore: 7.48f,
        ExternalScoreCount: 122405,
        ReleaseDate: DateTime.ParseExact("20261008", "yyyyMMdd", null).ToUniversalTime(),
        Episodes: 12,
        MediaType: "TV"
    );

    public static TitleMetadata FourthAnimeMetadata() => new(
        Type: TitleType.Anime,
        Provider: "jikan-edge",
        ExternalId: "61323",
        OriginalTitle: "Ao no Hako Season 2",
        Overview: null,
        Poster: new TitlePosterMetadata(
            OriginalFilename: "160267",
            Url: "https://cdn.myanimelist.net/images/anime/1990/160267.jpg"),
        TitleReleaseStatus: null,
        FetchedAt: DateTime.UtcNow,
        Rating: null,
        OriginalLanguage: null,
        ExternalScore: 8.27f,
        ExternalScoreCount: 113605,
        ReleaseDate: DateTime.ParseExact("20261004", "yyyyMMdd", null).ToUniversalTime(),
        Episodes: 12,
        MediaType: "TV"
    );

    public static List<TitleDetailsMetadata> GetMultipleDetails() =>
    [
        FirstAnimeDetailsMetadata(),
        SecondAnimeDetailsMetadata(),
    ];

    public static TitleDetailsMetadata FirstAnimeDetailsMetadata() => new(
        Type: TitleType.Anime,
        Provider: "MAL",
        ExternalId: "61987",
        OriginalTitle: "Kusuriya no Hitorigoto 3rd Season",
        Overview:
        "In the aftermath of the Shi Clan's rebellion, things have finally settled down, and Maomao has returned to her old life as a pharmacist in the pleasure district. One day, triggered by a breakfast served at the Verdigris House, Maomao senses an anomaly and begins investigating its true nature. Meanwhile, Jinshi, who has revealed his true identity as the Imperial brother and begun to face his heavy responsibilities, is deeply troubled by the final message left by Loulan: a warning of an impending \"disaster that will strike the nation.\" To make matters worse, rumors of a mysterious shrine maiden who deceives the people begin to spread, casting a dark shadow over the country of Li once again. From the depths of the inner court to the city streets, and across foreign borders—the world grows wider, and the stakes even higher for Maomao and Jinshi.",
        Poster: new TitlePosterMetadata(
            "160277",
            "https://cdn.myanimelist.net/images/anime/1028/160277.jpg"
        ),
        TitleReleaseStatus: TitleReleaseStatus.Releasing,
        FetchedAt: DateTime.Parse("2026-12-07T17:30:03.284Z").ToUniversalTime(),
        Rating: TitleRating.PG13,
        BackdropImageUrl: null,
        OriginalLanguage: "ja",
        ExternalScore: 8.59f,
        ExternalScoreCount: 25634,
        ReleaseDate: DateTime.Parse("2026-10-02").ToUniversalTime(),
        ExternalPopularity: 1201m,
        Runtime: null,
        Episodes: 12,
        MediaType: "TV",
        AverageRuntime: 24,
        Aired: AiredData.New(
            DateTime.Parse("2026-10-02").ToUniversalTime(),
            null
        ),
        Broadcast: BroadcastData.New(
            WeekDay.Friday,
            "23:00"
        ),
        AlternativeLinks: null,
        SocialLinks:
        [
            LinkData.New("Official Site", "https://kusuriyanohitorigoto.jp/season3/"),
            LinkData.New("@kusuriya_PR", "https://twitter.com/kusuriya_PR"),
        ],
        StreamingLinks:
        [
            LinkData.New("Crunchyroll", "https://www.crunchyroll.com/series/G3KHEVDJ7/the-apothecary-diaries"),
            LinkData.New("Netflix", "https://www.netflix.com/title/81712068")
        ],
        Relations:
        [
            RelationData.New(TitleRelationType.Prequel, "Kusuriya no Hitorigoto 2nd Season", "58514"),
            RelationData.New(TitleRelationType.Sequel, "Kusuriya no Hitorigoto 3rd Season Part 2", "62841")
        ],
        Genres:
        [
            new GenreMetadata("8", "jikan-edge", "Drama"),
            new GenreMetadata("7", "jikan-edge", "Mystery")
        ]
    );

    public static TitleDetailsMetadata SecondAnimeDetailsMetadata() => new(
        Type: TitleType.Anime,
        Provider: "MAL",
        ExternalId: "61967",
        OriginalTitle: "Black Clover 2nd Season",
        Overview:
        "As tyranny engulfs the Clover Kingdom, Asta and the Magic Knights launch a desperate raid on the Spade Kingdom to rescue their squad captains from the Dark Triad. But their mission leads them into a brutal battle against forces beyond anything they’ve ever faced. Now, Asta must rise above impossible odds to protect his friends and honor the promise he made to Yuno.",
        Poster: new TitlePosterMetadata(
            "160133",
            "https://cdn.myanimelist.net/images/anime/1857/160133.jpg"
        ),
        TitleReleaseStatus: TitleReleaseStatus.Releasing,
        FetchedAt: DateTime.Parse("2026-12-07T14:15:07.717Z").ToUniversalTime(),
        Rating: TitleRating.PG13,
        BackdropImageUrl: null,
        OriginalLanguage: "ja",
        ExternalScore: 8.89f,
        ExternalScoreCount: 27014,
        ReleaseDate: DateTime.Parse("2026-10-03").ToUniversalTime(),
        ExternalPopularity: 1502m,
        Runtime: null,
        Episodes: null,
        MediaType: "TV",
        AverageRuntime: 23,
        Aired: AiredData.New(
            DateTime.Parse("2026-10-03").ToUniversalTime(),
            null
        ),
        Broadcast: BroadcastData.New(
            WeekDay.Saturday,
            "23:00"
        ),
        AlternativeLinks: null,
        SocialLinks:
        [
            LinkData.New("Official Site", "https://bclover.jp"),
            LinkData.New("@bclover_PR", "https://twitter.com/bclover_PR"),
        ],
        StreamingLinks:
        [
            LinkData.New("Crunchyroll", "https://www.crunchyroll.com/series/GRE50KV36/black-clover"),
            LinkData.New("Apple TV Store",
                "https://click.justwatch.com/a?cx=eyJzY2hlbWEiOiJpZ2x1OmNvbS5zbm93cGxvd2FuYWx5dGljcy5zbm93cGxvdy9jb250ZXh0cy9qc29uc2NoZW1hLzEtMC0wIiwiZGF0YSI6W3sic2NoZW1hIjoiaWdsdTpjb20uanVzdHdhdGNoL2NsaWNrb3V0X2NvbnRleHQvanNvbnNjaGVtYS8xLTMtMiIsImRhdGEiOnsicHJvdmlkZXIiOiJBcHBsZSBUViBTdG9yZSIsIm1vbmV0aXphdGlvblR5cGUiOiJidXkiLCJwcmVzZW50YXRpb25UeXBlIjoiaGQiLCJjdXJyZW5jeSI6IkdCUCIsInByaWNlIjoyNy45OSwicGFydG5lcklkIjoyNDkwLCJwcm92aWRlcklkIjoyLCJjbGlja291dFR5cGUiOiJqdy1jb250ZW50LXBhcnRuZXItZXhwb3J0LWFwaSJ9fSx7InNjaGVtYSI6ImlnbHU6Y29tLmp1c3R3YXRjaC90aXRsZV9jb250ZXh0L2pzb25zY2hlbWEvMS0zLTAiLCJkYXRhIjp7InRpdGxlSWQiOjI5Njc5Nywib2JqZWN0VHlwZSI6InNob3ciLCJqd0VudGl0eUlkIjoidHMyOTY3OTciLCJzZWFzb25OdW1iZXIiOjUsImp3UmF3RW50aXR5SWQiOiJ0c3M2MDMyNjIifX1dfQ&r=https%3A%2F%2Ftv.apple.com%2Fgb%2Fshow%2Fblack-clover%2Fumc.cmc.6gqmc91ck9pom69irftn14m6k%3Fat%3D1000l3V2%26ct%3Dapp_tv%26itscg%3D30200%26itsct%3Djustwatch_tv&uct_country=gb"),
        ],
        Relations:
        [
            RelationData.New(TitleRelationType.Prequel, "Black Clover", "34572")
        ],
        Genres:
        [
            new GenreMetadata("1", "jikan-edge", "Action"),
            new GenreMetadata("10", "jikan-edge", "Fantasy")
        ]
    );
}