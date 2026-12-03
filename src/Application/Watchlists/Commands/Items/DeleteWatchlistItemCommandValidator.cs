using FluentValidation;

namespace Application.Watchlists.Commands.Items;

public class DeleteWatchlistItemCommandValidator : AbstractValidator<DeleteWatchlistItemCommand>
{
    public DeleteWatchlistItemCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required");
        
        RuleFor(x => x.WatchlistItemId)
            .NotEmpty()
            .WithMessage("WatchlistItemId is required");
    }
}