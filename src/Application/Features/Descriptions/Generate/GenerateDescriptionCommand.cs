using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Descriptions.Generate;

public record GenerateDescriptionCommand(
    Guid ListingId,
    bool IncludeHighlights = true,
    int HighlightCount = 5,
    string Language = "en-US") : IRequest<Result<GenerateDescriptionResult>>;

public record GenerateDescriptionResult(
    Guid Id,
    Guid ListingId,
    string Body,
    List<string> Highlights,
    int VersionNumber,
    string Source,
    bool IsCompliant);
