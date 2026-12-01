using FluentValidation;

namespace Application.Users.Commands.Picture;

public class DeleteUserPictureCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserPictureCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required");
    }
}