using FluentValidation;

namespace Application.Watchlists.Commands.Items;

public class DeleteWatchlistItemCommandValidator : AbstractValidator<DeleteWatchlistItemCommand>
{
    public DeleteWatchlistItemCommandValidator()
    {
        RuleFor(x => x.WatchlistItemId)
            .NotEmpty()
            .WithMessage("WatchlistItemId is required");
    }
}