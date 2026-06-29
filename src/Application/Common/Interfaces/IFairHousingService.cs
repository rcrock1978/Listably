using Listably.Domain.Common;

namespace Listably.Application.Common.Interfaces;

public sealed record ComplianceRequest
{
    public Guid DescriptionId { get; set; }
    public string Body { get; set; } = string.Empty;
    public string Language { get; set; } = "en-US";
}

public sealed record ComplianceResponse
{
    public string Status { get; set; } = "Passed";
    public List<FlaggedTerm> FlaggedTerms { get; set; } = [];
}

public sealed record FlaggedTerm
{
    public string Term { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public interface IFairHousingService
{
    Task<Result<ComplianceResponse>> CheckAsync(ComplianceRequest request, CancellationToken ct = default);
}
