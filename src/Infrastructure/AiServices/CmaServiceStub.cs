using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class CmaServiceStub : ICmaService
{
    public Task<Result<CmaResponse>> GenerateAsync(
        CmaRequest request, CancellationToken ct = default)
    {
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
        return Task.FromResult(Result.Success(response));
    }
}
