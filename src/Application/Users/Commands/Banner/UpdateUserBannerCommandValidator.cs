using FluentValidation;

namespace Application.Users.Commands.Banner;

public class UpdateUserBannerCommandValidator : AbstractValidator<UpdateUserBannerCommand>
{
    public UpdateUserBannerCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required.");
        
        RuleFor(x => x.OriginalFileName)
            .NotEmpty()
            .MaximumLength(255);
        
        RuleFor(x => x.FileUrl)
            .NotEmpty()
            .MaximumLength(2048);
    }
}