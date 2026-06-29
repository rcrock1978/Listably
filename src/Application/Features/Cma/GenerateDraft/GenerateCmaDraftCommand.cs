using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Cma.GenerateDraft;

public record GenerateCmaDraftCommand(Guid ListingId) : IRequest<Result<CmaDraftResult>>;

public record CmaDraftResult(
    Guid Id,
    List<ComparablePropertyResult> ComparableProperties,
    decimal SuggestedPriceRangeLow,
    decimal SuggestedPriceRangeHigh,
    string MarketNotes,
    DateTime GeneratedAt);

public record ComparablePropertyResult(string Address, decimal Price, decimal Sqft, double Distance);
