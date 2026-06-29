using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class FairHousingServiceStub : IFairHousingService
{
    private static readonly string[] ProhibitedTerms =
        ["perfect for families", "child-friendly", "executive", "exclusive", "bachelor pad"];

    public Task<Result<ComplianceResponse>> CheckAsync(
        ComplianceRequest request, CancellationToken ct = default)
    {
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

        return Task.FromResult(Result.Success(response));
    }
}
