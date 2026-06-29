using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Listings.GetById;

public class GetListingByIdHandler : IRequestHandler<GetListingByIdQuery, Result<ListingDetail>>
{
    private readonly IListingRepository _repository;

    public GetListingByIdHandler(IListingRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ListingDetail>> Handle(
        GetListingByIdQuery request, CancellationToken cancellationToken)
    {
        var listing = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (listing is null)
            return Result.Failure<ListingDetail>("Listing not found");

        return Result.Success(new ListingDetail(
            listing.Id, listing.ExternalMlsId, listing.State.ToString(),
            listing.PropertyData, 0, listing.CreatedOn, listing.UpdatedOn));
    }
}
