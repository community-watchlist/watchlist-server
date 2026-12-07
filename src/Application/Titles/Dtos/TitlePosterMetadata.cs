using Domain.Titles;
using Domain.Titles.Poster;

namespace Application.Titles.Dtos;

public record TitlePosterMetadata(
    string OriginalFilename,
    string Url)
{
    public static TitlePoster ToDomainModel(TitlePosterMetadata metadata, TitleId titleId)
        => TitlePoster.New(
            id: TitlePosterId.New(),
            titleId: titleId,
            originalFilename: metadata.OriginalFilename,
            fileUrl: metadata.Url);
}