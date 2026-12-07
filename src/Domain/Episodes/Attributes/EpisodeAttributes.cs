namespace Domain.Episodes.Attributes;

public class EpisodeAttributes
{
    public int? Runtime { get; set; }
    public string? PosterUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public float? ExternalScore { get; set; }
    public int? ExternalScoreCount { get; set; }
    public List<LinkData>? AlternativeLinks { get; set; }
    public List<LinkData>? StreamingLinks { get; set; }

    private EpisodeAttributes(
        int? runtime,
        string? posterUrl,
        DateTime? releaseDate,
        float? externalScore,
        int? externalScoreCount)
    {
        Runtime = runtime;
        PosterUrl = posterUrl;
        ReleaseDate = releaseDate;
        ExternalScore = externalScore;
        ExternalScoreCount = externalScoreCount;
    }

    public static EpisodeAttributes New(
        int? runtime,
        string? posterUrl,
        DateTime? releaseDate,
        float? externalScore,
        int? externalScoreCount,
        List<LinkData>? alternativeLinks,
        List<LinkData>? streamingLinks)
        => new(
            runtime,
            posterUrl,
            releaseDate,
            externalScore,
            externalScoreCount)
        {
            AlternativeLinks = alternativeLinks,
            StreamingLinks = streamingLinks
        };

    public void Update(
        int? runtime,
        string? posterUrl,
        DateTime? releaseDate,
        float? externalScore,
        int? externalScoreCount,
        List<LinkData>? alternativeLinks,
        List<LinkData>? streamingLinks)
    {
        Runtime = runtime;
        PosterUrl = posterUrl;
        ReleaseDate = releaseDate;
        ExternalScore = externalScore;
        ExternalScoreCount = externalScoreCount;
        AlternativeLinks = alternativeLinks;
        StreamingLinks = streamingLinks;
    }

    public static EpisodeAttributes Empty()
        => new(null, null, null, null, null);
}

public class LinkData
{
    public string? SiteName { get; set; }
    public string Url { get; set; }
    
    private LinkData(string? siteName, string url)
    {
        SiteName = siteName;
        Url = url;
    }
    
    public static LinkData New(string? siteName, string url)
        => new(siteName, url);
}