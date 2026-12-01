using Domain.Watchlists.Items;
using FluentValidation;

namespace Application.Watchlists.Commands.Items;

public class CreateWatchlistItemCommandValidator : AbstractValidator<CreateWatchlistItemCommand>
{
    public CreateWatchlistItemCommandValidator()
    {
        RuleFor(x => x.WatchlistId)
            .NotEmpty()
            .WithMessage("WatchlistId is required");
        
        RuleFor(x => x.TitleId)
            .NotEmpty()
            .WithMessage("TitleId is required");
        
        RuleFor(x => x.Status)
            .NotEmpty()
            .MaximumLength(32)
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