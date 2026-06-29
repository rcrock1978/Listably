using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.AiServices;

public class FairHousingService : IFairHousingService
{
    private readonly HttpClient _http;
    private readonly ILogger<FairHousingService> _logger;

    public FairHousingService(HttpClient http, ILogger<FairHousingService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<Result<ComplianceResponse>> CheckAsync(
        ComplianceRequest request, CancellationToken ct = default)
    {
        _logger.LogDebug("Calling AI compliance service: descriptionId={DescriptionId}", request.DescriptionId);

        try
        {
            var payload = new
            {
                descriptionId = request.DescriptionId.ToString(),
                body = request.Body,
                language = request.Language
            };

            var response = await _http.PostAsJsonAsync("/api/v1/compliance/check", payload, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ComplianceResponseBody>(cancellationToken: ct);
            if (result is null)
            {
                _logger.LogWarning("AI compliance returned empty response for description {DescriptionId}", request.DescriptionId);
                return Result.Failure<ComplianceResponse>("Empty response from AI service");
            }

            _logger.LogDebug("AI compliance result: status={Status}, flagged={FlaggedCount}",
                result.Status, result.FlaggedTerms?.Count ?? 0);

            return Result.Success(new ComplianceResponse
            {
                Status = result.Status,
                FlaggedTerms = result.FlaggedTerms
                    .Select(t => new FlaggedTerm { Term = t.Term, Reason = t.Reason })
                    .ToList()
            });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning("AI compliance HTTP request failed: {Error}", ex.Message);
            return Result.Failure<ComplianceResponse>($"AI service request failed: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("AI compliance request timed out for description {DescriptionId}", request.DescriptionId);
            return Result.Failure<ComplianceResponse>("AI service request timed out");
        }
    }

    private sealed class ComplianceResponseBody
    {
        public string Status { get; set; } = "Passed";
        public List<FlaggedTermBody> FlaggedTerms { get; set; } = [];
    }

    private sealed class FlaggedTermBody
    {
        public string Term { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
