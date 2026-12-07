using Application.Common.Interfaces.Repositories.Titles;
using Application.Titles.Exceptions;
using Domain.Titles;
using LanguageExt;
using MediatR;

namespace Application.Titles.Commands;

public record DeleteTitleCommand : IRequest<Either<TitleException, Title>>
{
    public required Guid TitleId { get; init; }
}

public class DeleteTitleCommandHandler(ITitleRepository titleRepository)
    : IRequestHandler<DeleteTitleCommand, Either<TitleException, Title>> 
{
    public async Task<Either<TitleException, Title>> Handle(
        DeleteTitleCommand request,
        CancellationToken cancellationToken)
    {
        var titleId = new TitleId(request.TitleId);
        var title = await titleRepository.GetById(titleId, null, cancellationToken);
        
        return await title.MatchAsync(
            t => DeleteEntity(t, cancellationToken),
            () => new TitleNotFoundException(titleId));
    }

    private async Task<Either<TitleException, Title>> DeleteEntity(Title title, CancellationToken cancellationToken)
    {
        try
        {
            await titleRepository.Delete(title, cancellationToken);
            await titleRepository.SaveChanges(cancellationToken);
            return title;
        }
        catch (Exception exception)
        {
            throw new TitleUnhandledException(title.Id, exception);
        }
    }
}