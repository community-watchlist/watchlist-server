using Domain.Watchlists.Items;
using FluentValidation;

namespace Application.Watchlists.Commands.Items;

public class UpdateWatchlistItemCommandValidator : AbstractValidator<UpdateWatchlistItemCommand>
{
    public UpdateWatchlistItemCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required");
        
        RuleFor(x => x.WatchlistItemId)
            .NotEmpty()
            .WithMessage("Watchlist Item Id is required");
        
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(WatchlistItemStatus.Contains)
            .WithMessage("Invalid watchlist item status");

        RuleFor(x => x.Progress)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Tags)
            .MaximumLength(255);

        RuleFor(x => x.Notes)
            .MaximumLength(1000);
        
        RuleFor(x => x.FinishedAt)
            .GreaterThanOrEqualTo(x => x.StartedAt!.Value)
            .When(x => x.StartedAt.HasValue && x.FinishedAt.HasValue);
    }
}