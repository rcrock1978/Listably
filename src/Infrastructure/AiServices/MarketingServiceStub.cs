using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.AiServices;

public class MarketingServiceStub : IMarketingService
{
    private readonly ILogger<MarketingServiceStub> _logger;

    public MarketingServiceStub(ILogger<MarketingServiceStub> logger)
    {
        _logger = logger;
    }

    public Task<Result<MarketingKitResponse>> BuildKitAsync(
        MarketingKitRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("STUB: Building marketing kit for listing {ListingId}, platforms={Platforms}",
            request.ListingId, string.Join(",", request.Platforms));

        var response = new MarketingKitResponse
        {
            SocialPosts = request.Platforms.Select(p => new SocialPost
            {
                Platform = p,
                Content = $"Just listed! Check out this amazing property. " +
                          $"Listing details available now. #JustListed #RealEstate"
            }).ToList(),
            EmailTemplate = "<html><body><h1>New Listing</h1><p>We're excited to present " +
                           "our newest listing. Contact us for a private showing.</p></body></html>"
        };

        _logger.LogDebug("STUB: Marketing kit built: {PostCount} posts", response.SocialPosts.Count);

        return Task.FromResult(Result.Success(response));
    }
}
