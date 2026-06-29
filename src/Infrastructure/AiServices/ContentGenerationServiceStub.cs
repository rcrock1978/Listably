using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class ContentGenerationServiceStub : IContentGenerationService
{
    public Task<Result<GenerateContentResponse>> GenerateAsync(
        GenerateContentRequest request, CancellationToken ct = default)
    {
        var response = new GenerateContentResponse
        {
            Body = $"Beautiful {request.HighlightCount}-bedroom home located in a prime neighborhood. " +
                   "This property features modern finishes, an open floor plan, and abundant natural light.",
            Highlights = ["Updated kitchen with stainless steel appliances",
                          "Hardwood floors throughout",
                          "Spacious master suite with walk-in closet",
                          "Private backyard with patio",
                          "Close to schools and shopping"]
        };
        return Task.FromResult(Result.Success(response));
    }
}
