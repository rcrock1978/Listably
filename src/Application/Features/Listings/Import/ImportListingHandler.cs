using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Listably.Domain.Enums;
using MediatR;

namespace Listably.Application.Features.Listings.Import;

public class ImportListingHandler : IRequestHandler<ImportListingCommand, Result<ImportListingResult>>
{
    private readonly IListingRepository _repository;
    private readonly IStorageService _storage;
    private readonly IMessageBus _bus;

    public ImportListingHandler(IListingRepository repository, IStorageService storage, IMessageBus bus)
    {
        _repository = repository;
        _storage = storage;
        _bus = bus;
    }

    public async Task<Result<ImportListingResult>> Handle(
        ImportListingCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.ExistsByMlsIdAsync(Guid.Empty, request.ExternalMlsId, cancellationToken);
        if (existing)
            return Result.Failure<ImportListingResult>("A listing with this MLS ID already exists");

        var listing = new Listing
        {
            ExternalMlsId = request.ExternalMlsId,
            PropertyData = request.PropertyData,
            TenantId = Guid.Empty
        };
        listing.Transition(ListingState.Ingested);

        var photoCount = 0;
        foreach (var photo in request.Photos)
        {
            try
            {
                var bytes = Convert.FromBase64String(photo);
                await _storage.SaveAsync("listings", bytes, $"{listing.Id}/{photoCount}.jpg", cancellationToken);
                photoCount++;
            }
            catch
            {
                // Skip corrupt photos
            }
        }

        await _repository.AddAsync(listing, cancellationToken);
        await _bus.PublishAsync(new ListingImportedEvent(listing.Id, listing.AgentAccountId, listing.TenantId), cancellationToken);

        return Result.Success(new ImportListingResult(
            listing.Id, listing.ExternalMlsId, listing.State.ToString(), photoCount, listing.CreatedOn));
    }
}

public record ListingImportedEvent(Guid ListingId, Guid AgentAccountId, Guid TenantId);
