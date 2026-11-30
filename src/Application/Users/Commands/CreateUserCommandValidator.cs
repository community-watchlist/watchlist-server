using Application.Users.Commands;
using Domain.Languages;
using FluentValidation;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.ClerkId).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(32);
        RuleFor(x => x.DisplayName).MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Bio).MaximumLength(255);
        RuleFor(x => x.LanguageCode)
            .Must(LanguageCode.Contains)
            .When(x => !string.IsNullOrWhiteSpace(x.LanguageCode))
            .WithMessage("Invalid language code.");
    }
}