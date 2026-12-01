using FluentValidation;

namespace Application.Titles.Commands;

public class RefreshTitleCommandValidator : AbstractValidator<RefreshTitleCommand>
{
    public RefreshTitleCommandValidator()
    {
        RuleFor(x => x.TitleId)
            .NotEmpty();
    }
}