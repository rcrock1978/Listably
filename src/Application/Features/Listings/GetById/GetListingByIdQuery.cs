using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Listings.GetById;

public record GetListingByIdQuery(Guid Id) : IRequest<Result<ListingDetail>>;

public record ListingDetail(
    Guid Id,
    string ExternalMlsId,
    string State,
    string PropertyData,
    int PhotoCount,
    DateTime CreatedAt,
    DateTime UpdatedAt);
