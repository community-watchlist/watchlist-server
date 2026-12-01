using FluentValidation;

namespace Application.Users.Commands.UserScores.UserScoreEpisodes;

public class UpdateUserScoreEpisodeCommandValidator : AbstractValidator<UpdateUserScoreEpisodeCommand>
{
    public UpdateUserScoreEpisodeCommandValidator()
    {
        RuleFor(x => x.EpisodeId)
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