using System.Text.Json.Serialization;
using Domain.Titles.Attributes;
using Infrastructure.Integrations.TMDB.Mappings;

namespace Infrastructure.Integrations.TMDB.Models.Responses;

public record ReleaseDatesApiResponseMeta
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("results")]
    public List<ReleaseDatesApiResponseData> Results { get; init; } = [];

    public static TitleRating GetUSTitleRating(ReleaseDatesApiResponseMeta metadata)
    {
        var usReleaseDates = metadata.Results.FirstOrDefault(x => x.Iso3166_1.Equals("US"));
        if (usReleaseDates == null) return TitleRating.NR;
        
        var releaseData = usReleaseDates.ReleaseDates.FirstOrDefault(x => !String.IsNullOrEmpty(x.Certification));
        if (releaseData == null) return TitleRating.NR;
        
        return RatingMapper.ToDomainModel(releaseData.Certification);
    }
}

