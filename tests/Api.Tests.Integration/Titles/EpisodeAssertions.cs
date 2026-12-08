using Api.Dtos.Episodes;
using Domain.Episodes;
using Domain.Episodes.Attributes;
using FluentAssertions;

namespace Api.Tests.Integration.Titles;

public static class EpisodeAssertions
{
    public static void AssertEpisode(Episode left, EpisodeDto right)
    {
        left.TitleId.Value.Should().Be(right.TitleId);
        left.Provider.Should().Be(right.Provider);
        left.ExternalId.Should().Be(right.ExternalId);
        left.OriginalTitle.Should().Be(right.Title);
        left.Overview.Should().Be(right.Overview);
        left.Position.Should().Be(right.Position);
        left.CreatedAt.Should().BeCloseTo(right.CreatedAt, TimeSpan.FromMilliseconds(5));
        left.Attributes?.Runtime.Should().Be(right.Runtime);
        left.Attributes?.PosterUrl.Should().Be(right.PosterUrl);
        left.Attributes?.ExternalScore.Should().Be(right.ExternalScore);
        left.Attributes?.ExternalScoreCount.Should().Be(right.ExternalScoreCount);
        left.Attributes?.AlternativeLinks?.Count.Should().Be(right.AlternativeLinks?.Count);
        foreach (var link in right.AlternativeLinks ?? [])
            AssertLinks(left.Attributes!.AlternativeLinks!, link);
        left.Attributes?.StreamingLinks?.Count.Should().Be(right.StreamingLinks?.Count);
        foreach (var link in right.StreamingLinks ?? [])
            AssertLinks(left.Attributes!.StreamingLinks!, link);
    }

    public static void AssertEpisode(IReadOnlyList<Episode> left, EpisodeShortDto right)
    {
        left.Any(x => x.TitleId.Value == right.TitleId).Should().BeTrue();
        left.Any(x => x.Provider == right.Provider).Should().BeTrue();
        left.Any(x => x.OriginalTitle == right.Title).Should().BeTrue();
        left.Any(x => x.Overview == right.Overview).Should().BeTrue();
        left.Any(x => x.Position == right.Position).Should().BeTrue();
        left.Any(x => x.Attributes?.Runtime == right.Runtime).Should().BeTrue();
        left.Any(x => x.Attributes?.PosterUrl == right.PosterUrl).Should().BeTrue();
        left.Any(x => right.ExternalScore == null && x.Attributes?.ExternalScore == null 
                      || x.Attributes!.ExternalScore.Equals(right.ExternalScore)).Should().BeTrue();
        left.Any(x => x.Attributes?.ExternalScoreCount == right.ExternalScoreCount).Should().BeTrue();
    }
    
    public static void AssertLinks(IReadOnlyList<LinkData> left, Link right)
    {
        left.Any(x => x.SiteName == right.SiteName).Should().BeTrue();
        left.Any(x => x.Url == right.Url).Should().BeTrue();
    }
}