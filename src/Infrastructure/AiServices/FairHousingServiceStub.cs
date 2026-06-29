using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.AiServices;

public class FairHousingServiceStub : IFairHousingService
{
    private static readonly string[] ProhibitedTerms =
        ["perfect for families", "child-friendly", "executive", "exclusive", "bachelor pad"];

    private readonly ILogger<FairHousingServiceStub> _logger;

    public FairHousingServiceStub(ILogger<FairHousingServiceStub> logger)
    {
        _logger = logger;
    }

    public Task<Result<ComplianceResponse>> CheckAsync(
        ComplianceRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("STUB: Running compliance check for description {DescriptionId}", request.DescriptionId);

        var flagged = ProhibitedTerms
            .Where(t => request.Body.Contains(t, StringComparison.OrdinalIgnoreCase))
            .Select(t => new FlaggedTerm
            {
                Term = t,
                Reason = $"Term '{t}' may imply familial status or other protected class preference"
            })
            .ToList();

        var response = new ComplianceResponse
        {
            Status = flagged.Count > 0 ? "Flagged" : "Passed",
            FlaggedTerms = flagged
        };

        _logger.LogDebug("STUB: Compliance result: status={Status}, flagged={Count}", response.Status, flagged.Count);

        return Task.FromResult(Result.Success(response));
    }
}
