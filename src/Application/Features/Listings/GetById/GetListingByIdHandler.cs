using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Features.Listings.GetById;

public class GetListingByIdHandler : IRequestHandler<GetListingByIdQuery, Result<ListingDetail>>
{
    private readonly IListingRepository _repository;
    private readonly ILogger<GetListingByIdHandler> _logger;

    public GetListingByIdHandler(IListingRepository repository, ILogger<GetListingByIdHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<ListingDetail>> Handle(
        GetListingByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Fetching listing {ListingId}", request.Id);

        var listing = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (listing is null)
        {
            _logger.LogWarning("Listing {ListingId} not found", request.Id);
            return Result.Failure<ListingDetail>("Listing not found");
        }

        _logger.LogTrace("Returning listing {ListingId}: {ExternalMlsId}, state={State}", listing.Id, listing.ExternalMlsId, listing.State);

        return Result.Success(new ListingDetail(
            listing.Id, listing.ExternalMlsId, listing.State.ToString(),
            listing.PropertyData, 0, listing.CreatedOn, listing.UpdatedOn));
    }
}
