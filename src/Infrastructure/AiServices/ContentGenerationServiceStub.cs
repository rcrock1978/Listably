using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.AiServices;

public class ContentGenerationServiceStub : IContentGenerationService
{
    private readonly ILogger<ContentGenerationServiceStub> _logger;

    public ContentGenerationServiceStub(ILogger<ContentGenerationServiceStub> logger)
    {
        _logger = logger;
    }

    public Task<Result<GenerateContentResponse>> GenerateAsync(
        GenerateContentRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("STUB: Generating content for listing {ListingId}, language={Language}",
            request.ListingId, request.Language);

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
