using FluentValidation;

namespace Application.Watchlists.Commands.Banner;

public class DeleteWatchlistBannerCommandValidator : AbstractValidator<DeleteWatchlistBannerCommand>
{
    public DeleteWatchlistBannerCommandValidator()
    {
        RuleFor(x => x.WatchlistId)
            .NotEmpty()
            .WithMessage("Watchlist Id is required");
    }
}