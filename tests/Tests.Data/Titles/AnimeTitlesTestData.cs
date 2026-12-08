using Domain.Common;
using Domain.Titles;
using Domain.Titles.Attributes;

namespace Tests.Data.Titles;

public static class AnimeTitlesTestData
{
    public static Title FirstTestAnime() => Title.New(
        id: TitleId.New(),
        type: TitleType.Anime,
        provider: "jikan-edge",
        externalId: "61987",
        originalTitle: "Kusuriya no Hitorigoto 3rd Season",
        overview:
        "In the aftermath of the Shi Clan's rebellion, things have finally settled down, and Maomao has returned to her old life as a pharmacist in the pleasure district. One day, triggered by a breakfast served at the Verdigris House, Maomao senses an anomaly and begins investigating its true nature. Meanwhile, Jinshi, who has revealed his true identity as the Imperial brother and begun to face his heavy responsibilities, is deeply troubled by the final message left by Loulan: a warning of an impending \"disaster that will strike the nation.\" To make matters worse, rumors of a mysterious shrine maiden who deceives the people begin to spread, casting a dark shadow over the country of Li once again. From the depths of the inner court to the city streets, and across foreign borders—the world grows wider, and the stakes even higher for Maomao and Jinshi.",
        titleReleaseStatus: TitleReleaseStatus.Releasing,
        fetchedAt: DateTime.UtcNow,
        attributes: TitleAttributes.New(
            rating: TitleRating.PG13,
            backdropImageUrl: null,
            originalLanguage: "ja",
            externalScore: 8.59f,
            externalScoreCount: 25634,
            releaseDate: DateTime.Parse("2026-10-02").ToUniversalTime(),
            externalPopularity: 1201m,
            runtime: null,
            episodes: 12,
            mediaType: "TV",
            averageRuntime: 24,
            aired: AiredData.New(DateTime.Parse("2026-10-02").ToUniversalTime(), null),
            broadcast: BroadcastData.New(WeekDay.Friday, "23:00"),
            alternativeLinks:
            [
                LinkData.New("AniDB", "https://anidb.net/perl-bin/animedb.pl?show=anime&aid=19444"),
                LinkData.New("ANN", "https://www.animenewsnetwork.com/encyclopedia/anime.php?id=37931"),
            ],
            socialLinks:
            [
                LinkData.New("Official Site", "https://kusuriyanohitorigoto.jp/season3/"),
                LinkData.New("Twitter", "https://twitter.com/kusuriya_PR")
            ],
            streamingLinks:
            [
                LinkData.New("Crunchyroll", "https://www.crunchyroll.com/series/G3KHEVDJ7/the-apothecary-diaries"),
                LinkData.New("Netflix", "https://www.netflix.com/title/81712068"),
            ],
            relations:
            [
                RelationData.New(TitleRelationType.Prequel, "Kusuriya no Hitorigoto 2nd Season", "58514"),
                RelationData.New(TitleRelationType.Sequel, "Kusuriya no Hitorigoto 3rd Season Part 2", "62841")
            ]
        )
    );

    public static Title SecondTestAnime() => Title.New(
        id: TitleId.New(),
        type: TitleType.Anime,
        provider: "jikan-edge",
        externalId: "61967",
        originalTitle: "Black Clover 2nd Season",
        overview:
        "As tyranny engulfs the Clover Kingdom, Asta and the Magic Knights launch a desperate raid on the Spade Kingdom to rescue their squad captains from the Dark Triad. But their mission leads them into a brutal battle against forces beyond anything they’ve ever faced. Now, Asta must rise above impossible odds to protect his friends and honor the promise he made to Yuno.",
        titleReleaseStatus: TitleReleaseStatus.Releasing,
        fetchedAt: DateTime.UtcNow,
        attributes: TitleAttributes.New(
            rating: TitleRating.PG13,
            backdropImageUrl: null,
            originalLanguage: "ja",
            externalScore: 8.89f,
            externalScoreCount: 27014,
            releaseDate: DateTime.Parse("2026-10-03").ToUniversalTime(),
            externalPopularity: 1502m,
            runtime: null,
            episodes: null,
            mediaType: "TV",
            averageRuntime: 23,
            aired: AiredData.New(DateTime.Parse("2026-10-03").ToUniversalTime(), null),
            broadcast: BroadcastData.New(WeekDay.Saturday, "23:00"),
            alternativeLinks:
            [
                LinkData.New("AniDB", "https://anidb.net/perl-bin/animedb.pl?show=anime&aid=19433"),
                LinkData.New("ANN", "https://www.animenewsnetwork.com/encyclopedia/anime.php?id=36880"),
            ],
            socialLinks:
            [
                LinkData.New("Official Site", "https://bclover.jp"),
                LinkData.New("Twitter", "https://twitter.com/bclover_PR")
            ],
            streamingLinks:
            [
                LinkData.New("Crunchyroll", "https://www.crunchyroll.com/series/GRE50KV36/black-clover"),
                LinkData.New("Apple TV Store",
                    "https://click.justwatch.com/a?cx=eyJzY2hlbWEiOiJpZ2x1OmNvbS5zbm93cGxvd2FuYWx5dGljcy5zbm93cGxvdy9jb250ZXh0cy9qc29uc2NoZW1hLzEtMC0wIiwiZGF0YSI6W3sic2NoZW1hIjoiaWdsdTpjb20uanVzdHdhdGNoL2NsaWNrb3V0X2NvbnRleHQvanNvbnNjaGVtYS8xLTMtMiIsImRhdGEiOnsicHJvdmlkZXIiOiJBcHBsZSBUViBTdG9yZSIsIm1vbmV0aXphdGlvblR5cGUiOiJidXkiLCJwcmVzZW50YXRpb25UeXBlIjoiaGQiLCJjdXJyZW5jeSI6IkdCUCIsInByaWNlIjoyNy45OSwicGFydG5lcklkIjoyNDkwLCJwcm92aWRlcklkIjoyLCJjbGlja291dFR5cGUiOiJqdy1jb250ZW50LXBhcnRuZXItZXhwb3J0LWFwaSJ9fSx7InNjaGVtYSI6ImlnbHU6Y29tLmp1c3R3YXRjaC90aXRsZV9jb250ZXh0L2pzb25zY2hlbWEvMS0zLTAiLCJkYXRhIjp7InRpdGxlSWQiOjI5Njc5Nywib2JqZWN0VHlwZSI6InNob3ciLCJqd0VudGl0eUlkIjoidHMyOTY3OTciLCJzZWFzb25OdW1iZXIiOjUsImp3UmF3RW50aXR5SWQiOiJ0c3M2MDMyNjIifX1dfQ&r=https%3A%2F%2Ftv.apple.com%2Fgb%2Fshow%2Fblack-clover%2Fumc.cmc.6gqmc91ck9pom69irftn14m6k%3Fat%3D1000l3V2%26ct%3Dapp_tv%26itscg%3D30200%26itsct%3Djustwatch_tv&uct_country=gb"),
            ],
            relations:
            [
                RelationData.New(TitleRelationType.Prequel, "Black Clover", "34572")
            ]
        )
    );
}