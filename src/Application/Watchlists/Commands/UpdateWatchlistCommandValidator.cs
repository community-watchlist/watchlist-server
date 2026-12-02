using FluentValidation;

namespace Application.Watchlists.Commands;

public class UpdateWatchlistCommandValidator : AbstractValidator<UpdateWatchlistCommand>
{
    public UpdateWatchlistCommandValidator()
    {
        RuleFor(x => x.WatchlistId)
            .NotEmpty()
            .WithMessage("Watchlist Id is required");
    }
}