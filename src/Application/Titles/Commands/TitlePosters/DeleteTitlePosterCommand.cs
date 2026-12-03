using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Exceptions;
using Domain.Titles.Poster;
using LanguageExt;
using MediatR;

namespace Application.Titles.Commands.TitlePosters;

public record DeleteTitlePosterCommand : IRequest<Either<TitlePosterException, TitlePoster>>
{
    public required Guid TitlePosterId { get; init; }
}

public class DeleteTitlePosterCommandHandler(
    ITitlePosterRepository titlePosterRepository)
    : IRequestHandler<DeleteTitlePosterCommand, Either<TitlePosterException, TitlePoster>>
{
    public async Task<Either<TitlePosterException, TitlePoster>> Handle(
        DeleteTitlePosterCommand request,
        CancellationToken cancellationToken)
    {
        var titlePosterId = new TitlePosterId(request.TitlePosterId);
        var titlePoster = await titlePosterRepository.GetById(titlePosterId, cancellationToken);

        return await titlePoster.MatchAsync(
            tp => DeleteEntity(tp, cancellationToken),
            () => new TitlePosterNotFoundException(titlePosterId));
    }
    
    private async Task<Either<TitlePosterException, TitlePoster>> DeleteEntity(
        TitlePoster titlePoster,
        CancellationToken cancellationToken)
    {
        try
        {
            var oldTitlePosterPath = titlePoster.FileUrl;
            
            if (File.Exists(oldTitlePosterPath))
            {
                File.Delete(oldTitlePosterPath);
            }
            
            await titlePosterRepository.Delete(titlePoster, cancellationToken);
            await titlePosterRepository.SaveChanges(cancellationToken);

            return titlePoster;
        }
        catch (Exception exception)
        {
            throw new TitlePosterUnhadledException(TitlePosterId.Empty(), exception);
        }
    }
}