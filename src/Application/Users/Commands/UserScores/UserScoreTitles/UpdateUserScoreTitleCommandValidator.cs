using FluentValidation;

namespace Application.Users.Commands.UserScores.UserScoreTitles;

public class UpdateUserScoreTitleCommandValidator : AbstractValidator<UpdateUserScoreTitleCommand>
{
    public UpdateUserScoreTitleCommandValidator()
    {
        RuleFor(x => x.TitleId)
            .NotEmpty()
            .WithMessage("Title id is required");
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User id is required");
        RuleFor(x => x.Score)
            .InclusiveBetween(1f, 10f)
            .WithMessage("Score must be between 1 and 10");
    }
}