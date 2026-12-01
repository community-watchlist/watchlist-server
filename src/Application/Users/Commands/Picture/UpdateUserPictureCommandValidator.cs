using FluentValidation;

namespace Application.Users.Commands.Picture;

public class UpdateUserPictureCommandValidator : AbstractValidator<UpdateUserPictureCommand>
{
    public UpdateUserPictureCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required");
        
        RuleFor(x => x.OriginalFileName)
            .NotEmpty()
            .MaximumLength(255);
        
        RuleFor(x => x.FileUrl)
            .NotNull()
            .MaximumLength(2048);
    }
}