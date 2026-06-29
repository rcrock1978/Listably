using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using Listably.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Features.Listings.Import;

public class ImportListingHandler : IRequestHandler<ImportListingCommand, Result<ImportListingResult>>
{
    private readonly IListingRepository _repository;
    private readonly IStorageService _storage;
    private readonly IMessageBus _bus;
    private readonly ILogger<ImportListingHandler> _logger;

    public ImportListingHandler(IListingRepository repository, IStorageService storage, IMessageBus bus,
        ILogger<ImportListingHandler> logger)
    {
        _repository = repository;
        _storage = storage;
        _bus = bus;
        _logger = logger;
    }

    public async Task<Result<ImportListingResult>> Handle(
        ImportListingCommand request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("[CRUD] [CREATE] Starting import for MLS {ExternalMlsId}", request.ExternalMlsId);

        var existing = await _repository.ExistsByMlsIdAsync(Guid.Empty, request.ExternalMlsId, cancellationToken);
        if (existing)
        {
            _logger.LogWarning("Import failed: listing with MLS {ExternalMlsId} already exists", request.ExternalMlsId);
            return Result.Failure<ImportListingResult>("A listing with this MLS ID already exists");
        }

        var listing = new Listing
        {
            ExternalMlsId = request.ExternalMlsId,
            PropertyData = request.PropertyData,
            TenantId = Guid.Empty
        };
        listing.Transition(ListingState.Ingested);

        var photoCount = 0;
        var corruptCount = 0;
        foreach (var photo in request.Photos)
        {
            try
            {
                var bytes = Convert.FromBase64String(photo);
                await _storage.SaveAsync("listings", bytes, $"{listing.Id}/{photoCount}.jpg", cancellationToken);
                _logger.LogTrace("Photo {Index} saved for listing {ListingId}", photoCount, listing.Id);
                photoCount++;
            }
            catch
            {
                corruptCount++;
                _logger.LogWarning("Skipped corrupt photo {Index} for listing {ListingId}", photoCount + corruptCount, listing.Id);
            }
        }

        _logger.LogInformation("[CRUD] [CREATE] Listing {ListingId} imported: MLS={ExternalMlsId}, Photos={PhotoCount}, Corrupt={CorruptCount}",
            listing.Id, request.ExternalMlsId, photoCount, corruptCount);

        await _repository.AddAsync(listing, cancellationToken);
        await _bus.PublishAsync(new ListingImportedEvent(listing.Id, listing.AgentAccountId, listing.TenantId), cancellationToken);

        _logger.LogDebug("Domain event ListingImportedEvent published for listing {ListingId}", listing.Id);

        return Result.Success(new ImportListingResult(
            listing.Id, listing.ExternalMlsId, listing.State.ToString(), photoCount, listing.CreatedOn));
    }
}

public record ListingImportedEvent(Guid ListingId, Guid AgentAccountId, Guid TenantId);
