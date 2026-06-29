using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.AiServices;

public class CmaServiceStub : ICmaService
{
    private readonly ILogger<CmaServiceStub> _logger;

    public CmaServiceStub(ILogger<CmaServiceStub> logger)
    {
        _logger = logger;
    }

    public Task<Result<CmaResponse>> GenerateAsync(
        CmaRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("STUB: Generating CMA for listing {ListingId}", request.ListingId);

        var response = new CmaResponse
        {
            ComparableProperties =
            [
                new ComparableProperty { Address = "456 Oak St", Price = 425000m, Sqft = 1750, Distance = 0.3 },
                new ComparableProperty { Address = "789 Pine Ave", Price = 460000m, Sqft = 1900, Distance = 0.5 },
                new ComparableProperty { Address = "321 Elm Dr", Price = 440000m, Sqft = 1820, Distance = 0.7 }
            ],
            SuggestedPriceRangeLow = 420000m,
            SuggestedPriceRangeHigh = 465000m,
            MarketNotes = "The local market shows stable demand with properties averaging 30 days on market. " +
                          "Recent comparable sales indicate strong pricing in this neighborhood."
        };

        _logger.LogDebug("STUB: CMA generated: {Count} comparables, range ${Low}-${High}",
            response.ComparableProperties.Count, response.SuggestedPriceRangeLow, response.SuggestedPriceRangeHigh);

        return Task.FromResult(Result.Success(response));
    }
}
