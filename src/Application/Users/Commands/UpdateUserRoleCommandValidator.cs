using Domain.Users;
using FluentValidation;

namespace Application.Users.Commands;

public class UpdateUserRoleCommandValidator : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User Id is required");
        
        RuleFor(x => x.CurrentUserId)
            .NotEmpty()
            .WithMessage("Current User Id is required");

        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(UserRole.Contains)
            .WithMessage($"Role must be '{UserRoleValues.Admin}' or '{UserRoleValues.User}'");
    }
}