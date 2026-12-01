using Domain.Languages;
using FluentValidation;

namespace Application.Users.Commands;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required.");
        
        RuleFor(x => x.Username)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(32);
        
        RuleFor(x => x.DisplayName)
            .MaximumLength(50);
        
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(255);
        
        RuleFor(x => x.Bio)
            .MaximumLength(255);

        RuleFor(x => x.LanguageCode)
            .NotEmpty()
            .MaximumLength(10)
            .Must(LanguageCode.Contains)
            .WithMessage("Invalid language code.");

        RuleFor(x => x.BirthDate).MaximumLength(32);
        RuleFor(x => x.Website).MaximumLength(255);
        RuleFor(x => x.Location).MaximumLength(100);
    }
}