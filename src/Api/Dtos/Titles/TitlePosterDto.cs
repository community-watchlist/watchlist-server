using Domain.Titles.Poster;

namespace Api.Dtos.Titles;

public record TitlePosterDto(
    Guid Id,
    Guid TitleId,
    string Filename,
    string FileUrl)
{
    public static TitlePosterDto FromDomainModel(TitlePoster data)
        => new TitlePosterDto(
            data.Id.Value,
            data.TitleId.Value,
            data.OriginalFileName,
            data.FileUrl
        );
}