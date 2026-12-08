using Api.Dtos.Titles;
using Domain.Titles;
using Domain.Titles.Attributes;
using FluentAssertions;

namespace Api.Tests.Integration.Titles;

public static class TitleAssertions
{
    public static void AssertTitle(Title left, IReadOnlyList<TitleShortDto> right)
    {
        right.Any(x => x.Type == left.Type.ToString()).Should().BeTrue();
        right.Any(x => x.Provider == left.Provider).Should().BeTrue();
        right.Any(x => x.Title == left.OriginalTitle).Should().BeTrue();
        right.Any(x => x.Overview == left.Overview).Should().BeTrue();
        right.Any(x => x.ReleaseStatus == left.TitleReleaseStatus.ToString()).Should().BeTrue();
        right.Any(x => x.TitleRating == left.Attributes?.Rating.ToString()).Should().BeTrue();
        right.Any(x => x.ExternalScore.Equals(left.Attributes?.ExternalScore)).Should().BeTrue();
        right.Any(x => x.ExternalScoreCount == left.Attributes?.ExternalScoreCount).Should().BeTrue();
        right.Any(x => x.ReleaseDate.Equals(left.Attributes?.ReleaseDate)).Should().BeTrue();
    }
    
    public static void AssertTitle(Title left, TitleDto right)
    {
        left.Id.Value.Should().Be(right.Id);
        left.Type.ToString().Should().Be(right.Type);
        left.Provider.Should().Be(right.Provider);
        left.OriginalTitle.Should().Be(right.Title);
        left.Overview.Should().Be(right.Overview);
        left.TitleReleaseStatus.ToString().Should().Be(right.ReleaseStatus);
        left.Poster?.FileUrl.Should().Be(right.TitlePosterUrl);
        left.CreatedAt.Should().BeCloseTo(right.CreatedAt, TimeSpan.FromMilliseconds(5));
        left.Attributes?.Rating.ToString().Should().Be(right.TitleRating);
        left.Attributes?.BackdropImageUrl.Should().Be(right.BackdropImageUrl);
        left.Attributes?.OriginalLanguage.Should().Be(right.OriginalLanguage);
        left.Attributes?.ExternalScore.Should().Be(right.ExternalScore);
        left.Attributes?.ExternalScoreCount.Should().Be(right.ExternalScoreCount);
        left.Attributes?.ExternalPopularity.Should().Be(right.ExternalPopularity);
        left.Attributes?.Runtime.Should().Be(right.Runtime);
        left.Attributes?.Episodes.Should().Be(right.Episodes);
        left.Attributes?.MediaType.Should().Be(right.MediaType);
        left.Attributes?.AverageRuntime.Should().Be(right.AverateRuntime);
        left.Attributes?.Broadcast?.WeekDay.ToString().Should().Be(right.BroadcastDay);
        left.Attributes?.Broadcast?.Time.Should().Be(right.BroadcastTime);
    }
    
    public static void AssertTitle(Title left, TitleDetailsDto right)
    {
        left.Id.Value.Should().Be(right.Id);
        left.Type.ToString().Should().Be(right.Type);
        left.Provider.Should().Be(right.Provider);
        left.ExternalId.Should().Be(right.ExternalId);
        left.OriginalTitle.Should().Be(right.Title);
        left.Overview.Should().Be(right.Overview);
        left.TitleReleaseStatus.ToString().Should().Be(right.ReleaseStatus);
        left.Poster?.FileUrl.Should().Be(right.TitlePosterUrl);
        left.CreatedAt.Should().BeCloseTo(right.CreatedAt, TimeSpan.FromMilliseconds(5));
        left.Attributes?.Rating.ToString().Should().Be(right.TitleRating);
        left.Attributes?.BackdropImageUrl.Should().Be(right.BackdropImageUrl);
        left.Attributes?.OriginalLanguage.Should().Be(right.OriginalLanguage);
        left.Attributes?.ExternalScore.Should().Be(right.ExternalScore);
        left.Attributes?.ExternalScoreCount.Should().Be(right.ExternalScoreCount);
        left.Attributes?.ExternalPopularity.Should().Be(right.ExternalPopularity);
        left.Attributes?.Runtime.Should().Be(right.Runtime);
        left.Attributes?.Episodes.Should().Be(right.Episodes);
        left.Attributes?.MediaType.Should().Be(right.MediaType);
        left.Attributes?.AverageRuntime.Should().Be(right.AverateRuntime);
        left.Attributes?.Broadcast?.WeekDay.ToString().Should().Be(right.Broadcast?.WeekDay);
        left.Attributes?.Broadcast?.Time.Should().Be(right.Broadcast?.Time);
        left.Attributes?.AlternativeLinks?.Count.Should().Be(right.AlternativeLinks?.Count);
        foreach (var link in right.AlternativeLinks ?? [])
            AssertLinks(left.Attributes!.AlternativeLinks!, link);
        left.Attributes?.SocialLinks?.Count.Should().Be(right.SocialLinks?.Count);
        foreach (var link in right.SocialLinks ?? [])
            AssertLinks(left.Attributes!.SocialLinks!, link);
        left.Attributes?.StreamingLinks?.Count.Should().Be(right.StreamingLinks?.Count);
        foreach (var link in right.StreamingLinks ?? [])
            AssertLinks(left.Attributes!.StreamingLinks!, link);
        left.Attributes?.Relations?.Count.Should().Be(right.Relations?.Count);
    }
    
    public static void AssertTitle(Title left, TitleLinksDto right)
    {
        left.Id.Value.Should().Be(right.Id);
        left.Type.ToString().Should().Be(right.Type);
        left.Provider.Should().Be(right.Provider);
        left.OriginalTitle.Should().Be(right.Title);
        
        left.Attributes?.AlternativeLinks?.Count.Should().Be(right.AlternativeLinks?.Count);
        foreach (var link in right.AlternativeLinks ?? [])
            AssertLinks(left.Attributes!.AlternativeLinks!, link);
        
        left.Attributes?.SocialLinks?.Count.Should().Be(right.SocialLinks?.Count);
        foreach (var link in right.SocialLinks ?? [])
            AssertLinks(left.Attributes!.SocialLinks!, link);
        
        left.Attributes?.StreamingLinks?.Count.Should().Be(right.StreamingLinks?.Count);
        foreach (var link in right.StreamingLinks ?? [])
            AssertLinks(left.Attributes!.StreamingLinks!, link);
    }

    public static void AssertTitle(Title left, TitleRelationsDto right)
    {
        left.Id.Value.Should().Be(right.Id);
        left.Type.ToString().Should().Be(right.Type);
        left.Provider.Should().Be(right.Provider);
        left.OriginalTitle.Should().Be(right.Title);
        
        left.Attributes?.Relations?.Count.Should().Be(right.Relations?.Count);
        foreach (var relation in right.Relations ?? [])
            AssertRelations(left.Attributes!.Relations!, relation);
    }
    
    public static void AssertLinks(IReadOnlyList<LinkData> left, Link right)
    {
        left.Any(x => x.SiteName == right.SiteName).Should().BeTrue();
        left.Any(x => x.Url == right.Url).Should().BeTrue();
    }
    
    public static void AssertRelations(IReadOnlyList<RelationData> left, Relation right)
    {
        left.Any(x => x.TitleRelationType.ToString() == right.Type).Should().BeTrue();
        left.Any(x => x.OriginalTitle == right.Title).Should().BeTrue();
        left.Any(x => x.ExternalId == right.ExternalId).Should().BeTrue();
    }
}