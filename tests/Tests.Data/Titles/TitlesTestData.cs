using Domain.Titles;
using Domain.Titles.Attributes;

namespace Tests.Data.Titles;

public static class TitlesTestData
{
    public static Title FirstTestTitle() => Title.New(
        id: TitleId.New(),
        type: TitleType.Anime,
        provider: "tmdb",
        externalId: $"tmdb-title-{Guid.NewGuid():N}",
        originalTitle: "Frieren: Beyond Journey's End",
        overview: "An elf mage journeys after defeating the Demon King.",
        titleReleaseStatus: TitleReleaseStatus.Finished,
        fetchedAt: DateTime.UtcNow,
        attributes: TitleAttributes.Empty());

    public static Title SecondTestTitle() => Title.New(
        id: TitleId.New(),
        type: TitleType.Series,
        provider: "tmdb",
        externalId: $"tmdb-title-{Guid.NewGuid():N}",
        originalTitle: "Breaking Bad",
        overview: "A chemistry teacher diagnosed with inoperable lung cancer turns to manufacturing methamphetamine.",
        titleReleaseStatus: TitleReleaseStatus.Finished,
        fetchedAt: DateTime.UtcNow,
        attributes: TitleAttributes.Empty());
}