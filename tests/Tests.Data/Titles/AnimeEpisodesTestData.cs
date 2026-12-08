using Domain.Episodes;
using Domain.Episodes.Attributes;
using Domain.Titles;

namespace Tests.Data.Titles;

public static class AnimeEpisodesTestData
{
    public static Episode FirstTestEpisodeOfFirstAnime(TitleId titleId) => Episode.New(
        id: EpisodeId.New(),
        titleId: titleId,
        provider: "jikan-edge",
        externalId: "61987@1",
        originalTitle: "Locusts",
        overview:
        "A locust plague is looming, and mysteriously, a book on insects belonging to the Shi clan appears.\n\n(Source: Crunchyroll)",
        position: 1,
        fetchedAt: DateTime.UtcNow,
        attributes: EpisodeAttributes.New(
            runtime: 24,
            posterUrl: null,
            releaseDate: DateTime.Parse("2026-10-02").ToUniversalTime(),
            externalScore: 4.33f,
            externalScoreCount: 187,
            alternativeLinks:
            [
                LinkData.New("MyAnimeList",
                    "https://myanimelist.net/anime/61987/Kusuriya_no_Hitorigoto_3rd_Season/episode/1"),
            ],
            streamingLinks: null
        )
    );

    public static Episode SecondTestEpisodeOfFirstAnime(TitleId titleId) => Episode.New(
        id: EpisodeId.New(),
        titleId: titleId,
        provider: "jikan-edge",
        externalId: "61987@2",
        originalTitle: "The Fire-Rat Cloak",
        overview:
        "An interesting cloak points Maomao's imagination towards international politics.",
        position: 2,
        fetchedAt: DateTime.UtcNow,
        attributes: EpisodeAttributes.New(
            runtime: 24,
            posterUrl: null,
            releaseDate: DateTime.Parse("2026-10-09").ToUniversalTime(),
            externalScore: 4.42f,
            externalScoreCount: 139,
            alternativeLinks:
            [
                LinkData.New("MyAnimeList",
                    "https://myanimelist.net/anime/61987/Kusuriya_no_Hitorigoto_3rd_Season/episode/2"),
            ],
            streamingLinks: null
        )
    );

    public static Episode FirstTestEpisodeOfSecondAnime(TitleId titleId) => Episode.New(
        id: EpisodeId.New(),
        titleId: titleId,
        provider: "jikan-edge",
        externalId: "61967@1",
        originalTitle: "The Battle Begins",
        overview: null,
        position: 1,
        fetchedAt: DateTime.UtcNow,
        attributes: EpisodeAttributes.New(
            runtime: 24,
            posterUrl: null,
            releaseDate: DateTime.Parse("2026-10-03").ToUniversalTime(),
            externalScore: 4.46f,
            externalScoreCount: 188,
            alternativeLinks:
            [
                LinkData.New("MyAnimeList",
                    "https://myanimelist.net/anime/61967/Black_Clover_2nd_Season/episode/1"),
            ],
            streamingLinks: null
        )
    );
    
    public static Episode SecondTestEpisodeOfSecondAnime(TitleId titleId) => Episode.New(
        id: EpisodeId.New(),
        titleId: titleId,
        provider: "jikan-edge",
        externalId: "61967@2",
        originalTitle: "The Door to Hell",
        overview: null,
        position: 2,
        fetchedAt: DateTime.UtcNow,
        attributes: EpisodeAttributes.New(
            runtime: null,
            posterUrl: null,
            releaseDate: DateTime.Parse("2026-10-10").ToUniversalTime(),
            externalScore: 4.45f,
            externalScoreCount: 128,
            alternativeLinks:
            [
                LinkData.New("MyAnimeList",
                    "https://myanimelist.net/anime/61967/Black_Clover_2nd_Season/episode/2"),
            ],
            streamingLinks: null
        )
    );
}