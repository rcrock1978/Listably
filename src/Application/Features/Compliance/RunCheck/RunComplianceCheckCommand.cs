using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Compliance.RunCheck;

public record RunComplianceCheckCommand(
    Guid ListingId,
    Guid DescriptionId) : IRequest<Result<ComplianceCheckResult>>;

public record ComplianceCheckResult(
    Guid Id,
    string Status,
    List<FlaggedTermResult> FlaggedTerms,
    DateTime CheckedAt);

public record FlaggedTermResult(string Term, string Reason);
