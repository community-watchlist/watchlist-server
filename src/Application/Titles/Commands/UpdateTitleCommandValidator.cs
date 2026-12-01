using Domain.Titles;
using FluentValidation;

namespace Application.Titles.Commands;

public class UpdateTitleCommandValidator : AbstractValidator<UpdateTitleCommand>
{
    public UpdateTitleCommandValidator()
    {
        RuleFor(x => x.TitleId).NotNull().NotEmpty();
        RuleFor(c => c.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
        RuleFor(x => x.Provider).NotEmpty().MaximumLength(32);
        RuleFor(x => x.ExternalId).NotEmpty().MaximumLength(64);
        RuleFor(x => x.OriginalTitle).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Overview).MaximumLength(32);
        RuleFor(x => x.TitleReleaseStatus)
            .Must(x => x == null || TitleReleaseStatus.Contains(x))
            .WithMessage("Title release status must be one of the allowed values");
        
    }
}