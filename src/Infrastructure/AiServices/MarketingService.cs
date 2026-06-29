using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class MarketingService : IMarketingService
{
    private readonly HttpClient _http;

    public MarketingService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Result<MarketingKitResponse>> BuildKitAsync(
        MarketingKitRequest request, CancellationToken ct = default)
    {
        try
        {
            var payload = new
            {
                listingId = request.ListingId.ToString(),
                descriptionId = request.DescriptionId.ToString(),
                platforms = request.Platforms,
                brandTemplateId = request.BrandTemplateId?.ToString()
            };

            var response = await _http.PostAsJsonAsync("/api/v1/marketing/build", payload, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<MarketingResponseBody>(cancellationToken: ct);
            if (result is null)
                return Result.Failure<MarketingKitResponse>("Empty response from AI service");

            return Result.Success(new MarketingKitResponse
            {
                SocialPosts = result.SocialPosts
                    .Select(s => new SocialPost
                    {
                        Platform = s.Platform,
                        Content = s.Content
                    })
                    .ToList(),
                EmailTemplate = result.EmailTemplate
            });
        }
        catch (HttpRequestException ex)
        {
            return Result.Failure<MarketingKitResponse>($"AI service request failed: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<MarketingKitResponse>("AI service request timed out");
        }
    }

    private sealed class MarketingResponseBody
    {
        public List<SocialPostBody> SocialPosts { get; set; } = [];
        public string EmailTemplate { get; set; } = string.Empty;
    }

    private sealed class SocialPostBody
    {
        public string Platform { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
