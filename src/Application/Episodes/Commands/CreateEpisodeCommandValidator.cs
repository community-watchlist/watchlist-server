using Domain.Titles;
using FluentValidation;

namespace Application.Episodes.Commands;

public class CreateEpisodeCommandValidator : AbstractValidator<CreateEpisodeCommand>
{
    public CreateEpisodeCommandValidator()
    {
        RuleFor(c => c.TitleId)
            .NotEmpty(); 
        RuleFor(x => x.Provider).NotEmpty().MaximumLength(32);
        RuleFor(x => x.ExternalId).NotEmpty().MaximumLength(64);
        RuleFor(x => x.OriginalTitle).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Overview).MaximumLength(2048);
        RuleFor(x => x.Position).NotEmpty().GreaterThan(0);
            
    }
}