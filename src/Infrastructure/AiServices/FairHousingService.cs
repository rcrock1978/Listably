using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class FairHousingService : IFairHousingService
{
    private readonly HttpClient _http;

    public FairHousingService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Result<ComplianceResponse>> CheckAsync(
        ComplianceRequest request, CancellationToken ct = default)
    {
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
                return Result.Failure<ComplianceResponse>("Empty response from AI service");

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
            return Result.Failure<ComplianceResponse>($"AI service request failed: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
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
