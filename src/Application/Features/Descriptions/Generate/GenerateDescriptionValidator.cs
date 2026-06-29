using FluentValidation;

namespace Listably.Application.Features.Descriptions.Generate;

public class GenerateDescriptionValidator : AbstractValidator<GenerateDescriptionCommand>
{
    public GenerateDescriptionValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.HighlightCount).InclusiveBetween(1, 10);
        RuleFor(x => x.Language).NotEmpty().MaximumLength(20);
    }
}
