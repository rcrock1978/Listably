using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Listings.Import;

public record ImportListingCommand(
    string ExternalMlsId,
    string PropertyData,
    List<string> Photos) : IRequest<Result<ImportListingResult>>;

public record ImportListingResult(
    Guid Id,
    string ExternalMlsId,
    string State,
    int PhotoCount,
    DateTime CreatedAt);
