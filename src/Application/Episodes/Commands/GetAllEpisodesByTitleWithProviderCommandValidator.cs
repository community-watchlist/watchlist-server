using Domain.Titles;
using FluentValidation;

namespace Application.Episodes.Commands;

public class GetAllEpisodesByTitleWithProviderCommandValidator : AbstractValidator<GetAllEpisodesByTitleWithProviderCommand>
{
    public GetAllEpisodesByTitleWithProviderCommandValidator()
    {
        RuleFor(x => x.TitleId).NotEmpty();
        RuleFor(x => x.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
    }
}