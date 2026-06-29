using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.AiServices;

public class ContentGenerationService : IContentGenerationService
{
    private readonly HttpClient _http;
    private readonly ILogger<ContentGenerationService> _logger;

    public ContentGenerationService(HttpClient http, ILogger<ContentGenerationService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<Result<GenerateContentResponse>> GenerateAsync(
        GenerateContentRequest request, CancellationToken ct = default)
    {
        _logger.LogDebug("Calling AI generation service: listingId={ListingId}, language={Language}",
            request.ListingId, request.Language);

        try
        {
            var payload = new
            {
                listingId = request.ListingId.ToString(),
                propertyData = request.PropertyData,
                includeHighlights = request.IncludeHighlights,
                highlightCount = request.HighlightCount,
                language = request.Language
            };

            var response = await _http.PostAsJsonAsync("/api/v1/generation/generate", payload, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GenerationResponse>(cancellationToken: ct);
            if (result is null)
            {
                _logger.LogWarning("AI generation returned empty response for listing {ListingId}", request.ListingId);
                return Result.Failure<GenerateContentResponse>("Empty response from AI service");
            }

            _logger.LogDebug("AI generation succeeded for listing {ListingId}: bodyLen={BodyLen}, highlights={HighlightCount}",
                request.ListingId, result.Body?.Length ?? 0, result.Highlights?.Count ?? 0);

            return Result.Success(new GenerateContentResponse
            {
                Body = result.Body,
                Highlights = result.Highlights
            });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning("AI generation HTTP request failed: {Error}", ex.Message);
            return Result.Failure<GenerateContentResponse>($"AI service request failed: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("AI generation request timed out for listing {ListingId}", request.ListingId);
            return Result.Failure<GenerateContentResponse>("AI service request timed out");
        }
    }

    private sealed class GenerationResponse
    {
        public string Body { get; set; } = string.Empty;
        public List<string> Highlights { get; set; } = [];
    }
}
