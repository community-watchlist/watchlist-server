using FluentValidation;

namespace Application.Users.Commands.Banner;

public class DeleteUserBannerCommandValidator : AbstractValidator<DeleteUserBannerCommand>
{
    public DeleteUserBannerCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required");
    }
}