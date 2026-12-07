using FluentValidation;

namespace Application.Watchlists.Commands.Banner;

public class DeleteWatchlistBannerCommandValidator : AbstractValidator<DeleteWatchlistBannerCommand>
{
    public DeleteWatchlistBannerCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required");
    }
}