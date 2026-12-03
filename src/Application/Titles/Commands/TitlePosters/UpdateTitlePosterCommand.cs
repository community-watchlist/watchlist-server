using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Exceptions;
using Domain.Titles.Poster;
using LanguageExt;
using MediatR;

namespace Application.Titles.Commands.TitlePosters;

public record UpdateTitlePosterCommand : IRequest<Either<TitlePosterException, TitlePoster>>
{
    public required Guid TitlePosterId { get; init; }
    public required FileStream FileStream { get; init; } 
    public required string FileName { get; init; } 
}

public class UpdateTitlePosterCommandHandler(
    ITitleRepository titleRepository,
    ITitlePosterRepository titlePosterRepository)
    : IRequestHandler<UpdateTitlePosterCommand, Either<TitlePosterException, TitlePoster>>
{
    public async Task<Either<TitlePosterException, TitlePoster>> Handle(
        UpdateTitlePosterCommand request,
        CancellationToken cancellationToken)
    {
        var titlePosterId = new TitlePosterId(request.TitlePosterId);
        var titlePoster = await titlePosterRepository.GetById(titlePosterId, cancellationToken);

        return await titlePoster.MatchAsync(
            tp => UpdateEntity(tp, request, cancellationToken),
            () => new TitlePosterNotFoundException(titlePosterId));
    }
    
    private async Task<Either<TitlePosterException, TitlePoster>> UpdateEntity(
        TitlePoster titlePoster,
        UpdateTitlePosterCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var oldTitlePosterPath = titlePoster.FileUrl;
            var fileExtension = Path.GetExtension(request.FileName);
            var filePath = TitlePoster.LocalFileStoragePath + titlePoster.Id + fileExtension;
            
            // Remove old image from the filesystem
            if (File.Exists(oldTitlePosterPath))
            {
                File.Delete(oldTitlePosterPath);
            }
            
            // Upload the image to the filesystem
            await using var write = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            await request.FileStream.CopyToAsync(write);
            await write.FlushAsync();
            
            // Update titlePoster
            titlePoster.Update(request.FileName, filePath);
            var updatedTitlePoster = await titlePosterRepository.Update(titlePoster, cancellationToken);
            await titlePosterRepository.SaveChanges(cancellationToken);

            return updatedTitlePoster;
        }
        catch (Exception exception)
        {
            throw new TitlePosterUnhadledException(TitlePosterId.Empty(), exception);
        }
    }
}