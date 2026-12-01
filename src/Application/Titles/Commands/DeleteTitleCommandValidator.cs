using Domain.Titles;
using FluentValidation;

namespace Application.Titles.Commands;

public class DeleteTitleCommandValidator : AbstractValidator<DeleteTitleCommand>
{
    public DeleteTitleCommandValidator()
    {
        RuleFor(x => x.TitleId)
            .NotEmpty();
    }
}