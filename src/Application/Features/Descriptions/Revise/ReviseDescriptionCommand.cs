using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Descriptions.Revise;

public record ReviseDescriptionCommand(
    Guid ListingId,
    Guid DescriptionId,
    string Mode,
    string? Body,
    List<string>? Highlights,
    Guid? ComplianceCheckId) : IRequest<Result<ReviseDescriptionResult>>;

public record ReviseDescriptionResult(
    Guid Id,
    int VersionNumber,
    string Source,
    string Body,
    List<string> Highlights,
    bool IsCompliant);
