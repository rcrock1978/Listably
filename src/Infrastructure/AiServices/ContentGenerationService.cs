using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class ContentGenerationService : IContentGenerationService
{
    private readonly HttpClient _http;

    public ContentGenerationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Result<GenerateContentResponse>> GenerateAsync(
        GenerateContentRequest request, CancellationToken ct = default)
    {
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
                return Result.Failure<GenerateContentResponse>("Empty response from AI service");

            return Result.Success(new GenerateContentResponse
            {
                Body = result.Body,
                Highlights = result.Highlights
            });
        }
        catch (HttpRequestException ex)
        {
            return Result.Failure<GenerateContentResponse>($"AI service request failed: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<GenerateContentResponse>("AI service request timed out");
        }
    }

    private sealed class GenerationResponse
    {
        public string Body { get; set; } = string.Empty;
        public List<string> Highlights { get; set; } = [];
    }
}
