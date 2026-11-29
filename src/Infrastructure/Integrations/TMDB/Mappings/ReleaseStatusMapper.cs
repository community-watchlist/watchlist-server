using Domain.Titles;

namespace Infrastructure.Integrations.TMDB.Mappings;

public static class ReleaseStatusMapper
{
    public static TitleReleaseStatus ToDomainModel(string? status)
    {
        return status?.Trim().ToLowerInvariant() switch
        {
            "remored" => TitleReleaseStatus.NotYetReleased,
            "planned" => TitleReleaseStatus.NotYetReleased,
            "in production" => TitleReleaseStatus.NotYetReleased,
            "post production" => TitleReleaseStatus.NotYetReleased,
            "released" => TitleReleaseStatus.Finished,
            "cancelled" => TitleReleaseStatus.Cancelled,
            _ => TitleReleaseStatus.NotYetReleased
        };
    }
    
}