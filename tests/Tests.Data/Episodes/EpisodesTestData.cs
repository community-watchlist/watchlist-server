using Domain.Episodes;
using Domain.Episodes.Attributes;
using Domain.Titles;

namespace Tests.Data.Episodes;

public static class EpisodesTestData
{
    public static Episode FirstTestEpisode(TitleId titleId) => Episode.New(
        id: EpisodeId.New(),
        titleId: titleId,
        provider: "tmdb",
        externalId: "tmdb-ep-101",
        originalTitle: "The Journey's End",
        overview: "First episode overview",
        position: 1,
        fetchedAt: DateTime.UtcNow,
        attributes: EpisodeAttributes.Empty());
}