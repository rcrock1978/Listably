using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class MarketingServiceStub : IMarketingService
{
    public Task<Result<MarketingKitResponse>> BuildKitAsync(
        MarketingKitRequest request, CancellationToken ct = default)
    {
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
        return Task.FromResult(Result.Success(response));
    }
}
