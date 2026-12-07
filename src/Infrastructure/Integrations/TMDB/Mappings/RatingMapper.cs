using Domain.Titles.Attributes;

namespace Infrastructure.Integrations.TMDB.Mappings;

public static class RatingMapper
{
    public static TitleRating ToDomainModel(string? rating)
    {
        if (string.IsNullOrEmpty(rating)) return TitleRating.NR;
        
        return rating.Trim().ToLowerInvariant() switch
        {
            var value when value.StartsWith("not rated") => TitleRating.NR,
            var value when value.StartsWith("nc-17") => TitleRating.NC17,
            var value when value.StartsWith("r") => TitleRating.R,
            var value when value.StartsWith("pg-13") => TitleRating.PG13,
            var value when value.StartsWith("pg") => TitleRating.PG,
            var value when value.StartsWith("g") => TitleRating.G,
            _ => TitleRating.NR
        };
    }
    
}