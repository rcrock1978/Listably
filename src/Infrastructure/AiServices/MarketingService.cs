using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.AiServices;

public class MarketingService : IMarketingService
{
    private readonly HttpClient _http;
    private readonly ILogger<MarketingService> _logger;

    public MarketingService(HttpClient http, ILogger<MarketingService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<Result<MarketingKitResponse>> BuildKitAsync(
        MarketingKitRequest request, CancellationToken ct = default)
    {
        _logger.LogDebug("Calling AI marketing service: listingId={ListingId}, platforms={Platforms}",
            request.ListingId, string.Join(",", request.Platforms));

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
            {
                _logger.LogWarning("AI marketing returned empty response for listing {ListingId}", request.ListingId);
                return Result.Failure<MarketingKitResponse>("Empty response from AI service");
            }

            _logger.LogDebug("AI marketing succeeded: {PostCount} posts", result.SocialPosts?.Count ?? 0);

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
            _logger.LogWarning("AI marketing HTTP request failed: {Error}", ex.Message);
            return Result.Failure<MarketingKitResponse>($"AI service request failed: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("AI marketing request timed out for listing {ListingId}", request.ListingId);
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
