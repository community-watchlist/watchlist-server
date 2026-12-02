using FluentValidation;

namespace Application.Users.Commands.UserScores.UserScoreTitles;

public class DeleteUserScoreTitleCommandValidator : AbstractValidator<DeleteUserScoreTitleCommand>
{
    public DeleteUserScoreTitleCommandValidator()
    {
        RuleFor(x => x.TitleId)
            .NotEmpty()
            .WithMessage("Title id is required");
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User id is required");
    }
}