using FluentValidation;

namespace Application.Watchlists.Commands.Banner;

public class UpdateWatchlistBannerCommandValidator : AbstractValidator<UpdateWatchlistBannerCommand>
{
    public UpdateWatchlistBannerCommandValidator()
    {
        RuleFor(x => x.WatchlistId)
            .NotEmpty()
            .WithMessage("Watchlist Id is required");
        RuleFor(x => x.OriginalFileName)
            .NotEmpty()
            .MaximumLength(255);
        RuleFor(x => x.FileUrl)
            .NotEmpty()
            .MaximumLength(2048);
    }
}