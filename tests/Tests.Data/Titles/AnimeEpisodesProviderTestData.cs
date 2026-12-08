using Application.Episodes.Dtos;
using Domain.Episodes.Attributes;

namespace Tests.Data.Titles;

public static class AnimeEpisodesProviderTestData
{
    public static List<EpisodeMetadata> GetMultipleEpisodes() =>
    [
        FirstEpisodeMetadataOfFirstAnime(),
        SecondEpisodeMetadataOfFirstAnime(),
        ThirdEpisodeMetadataOfFirstAnime(),
        FirstEpisodeMetadataOfSecondAnime(),
        SecondEpisodeMetadataOfSecondAnime(),
    ];

    public static EpisodeMetadata FirstEpisodeMetadataOfFirstAnime() => new(
        Provider: "jikan-edge",
        ExternalId: "61987@1",
        ExternalTitleId: "61987",
        OriginalTitle: "Locusts",
        Overview: "A locust plague is looming, and mysteriously, a book on insects belonging to the Shi clan appears.",
        Position: 1,
        FetchedAt: DateTime.Parse("2026-12-08T07:18:45.699Z").ToUniversalTime(),
        Runtime: 24,
        PosterUrl: null,
        ReleaseDate: DateTime.Parse("2026-10-02").ToUniversalTime(),
        ExternalScore: 4.33f,
        ExternalScoreCount: 187,
        AlternativeLinks:
        [
            LinkData.New("MyAnimeList",
                "https://myanimelist.net/anime/61987/Kusuriya_no_Hitorigoto_3rd_Season/episode/1")
        ],
        StreamingLinks: null
    );

    public static EpisodeMetadata SecondEpisodeMetadataOfFirstAnime() => new(
        Provider: "jikan-edge",
        ExternalId: "61987@2",
        ExternalTitleId: "61987",
        OriginalTitle: "The Fire-Rat Cloak",
        Overview: "An interesting cloak points Maomao's imagination towards international politics.",
        Position: 2,
        FetchedAt: DateTime.UtcNow, 
        Runtime: 24,
        PosterUrl: null,
        ReleaseDate: DateTime.Parse("2026-10-09").ToUniversalTime(),
        ExternalScore: 4.42f,
        ExternalScoreCount: 139,
        AlternativeLinks:
        [
            LinkData.New("MyAnimeList",
                "https://myanimelist.net/anime/61987/Kusuriya_no_Hitorigoto_3rd_Season/episode/2")
        ],
        StreamingLinks: null
    );

    public static EpisodeMetadata ThirdEpisodeMetadataOfFirstAnime() => new(
        Provider: "jikan-edge",
        ExternalId: "61987@3",
        ExternalTitleId: "61987",
        OriginalTitle: "Let Them Eat Cake",
        Overview:
        "Maomao treats a sick girl, but food poisoning and malnutrition are not the true problems that need solving.",
        Position: 3,
        FetchedAt: DateTime.UtcNow,
        Runtime: 24,
        PosterUrl: null,
        ReleaseDate: DateTime.Parse("2026-10-16").ToUniversalTime(),
        ExternalScore: 4.44f,
        ExternalScoreCount: 139,
        AlternativeLinks:
        [
            LinkData.New("MyAnimeList",
                "https://myanimelist.net/anime/61987/Kusuriya_no_Hitorigoto_3rd_Season/episode/3")
        ],
        StreamingLinks: null
    );

    public static EpisodeMetadata FirstEpisodeMetadataOfSecondAnime() => new(
        Provider: "jikan-edge",
        ExternalId: "61967@1",
        ExternalTitleId: "61967",
        OriginalTitle: "The Battle Begins",
        Overview: null,
        Position: 1,
        FetchedAt: DateTime.UtcNow,
        Runtime: 24,
        PosterUrl: null,
        ReleaseDate: DateTime.Parse("2026-10-03"),
        ExternalScore: 4.46f,
        ExternalScoreCount: null,
        AlternativeLinks:
        [
            LinkData.New("MyAnimeList", "https://myanimelist.net/anime/61967/Black_Clover_2nd_Season/episode/1")
        ],
        StreamingLinks: null
    );

    public static EpisodeMetadata SecondEpisodeMetadataOfSecondAnime() => new(
        Provider: "jikan-edge",
        ExternalId: "61967@2",
        ExternalTitleId: "61967",
        OriginalTitle: "The Door to Hell",
        Overview: null,
        Position: 2,
        FetchedAt: DateTime.UtcNow,
        Runtime: null,
        PosterUrl: null,
        ReleaseDate: DateTime.Parse("2026-10-10"),
        ExternalScore: 4.45f,
        ExternalScoreCount: null,
        AlternativeLinks:
        [
            LinkData.New("MyAnimeList", "https://myanimelist.net/anime/61967/Black_Clover_2nd_Season/episode/2")
        ],
        StreamingLinks: null
    );
}