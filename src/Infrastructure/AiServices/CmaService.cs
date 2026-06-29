using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;

namespace Listably.Infrastructure.AiServices;

public class CmaService : ICmaService
{
    private readonly HttpClient _http;

    public CmaService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Result<CmaResponse>> GenerateAsync(
        CmaRequest request, CancellationToken ct = default)
    {
        try
        {
            var payload = new
            {
                listingId = request.ListingId.ToString(),
                propertyData = request.PropertyData,
                location = request.Location
            };

            var response = await _http.PostAsJsonAsync("/api/v1/cma/generate", payload, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<CmaResponseBody>(cancellationToken: ct);
            if (result is null)
                return Result.Failure<CmaResponse>("Empty response from AI service");

            return Result.Success(new CmaResponse
            {
                ComparableProperties = result.ComparableProperties
                    .Select(c => new ComparableProperty
                    {
                        Address = c.Address,
                        Price = c.Price,
                        Sqft = c.Sqft,
                        Distance = c.Distance
                    })
                    .ToList(),
                SuggestedPriceRangeLow = result.SuggestedPriceRangeLow,
                SuggestedPriceRangeHigh = result.SuggestedPriceRangeHigh,
                MarketNotes = result.MarketNotes
            });
        }
        catch (HttpRequestException ex)
        {
            return Result.Failure<CmaResponse>($"AI service request failed: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return Result.Failure<CmaResponse>("AI service request timed out");
        }
    }

    private sealed class CmaResponseBody
    {
        public List<ComparablePropertyBody> ComparableProperties { get; set; } = [];
        public decimal SuggestedPriceRangeLow { get; set; }
        public decimal SuggestedPriceRangeHigh { get; set; }
        public string MarketNotes { get; set; } = string.Empty;
    }

    private sealed class ComparablePropertyBody
    {
        public string Address { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Sqft { get; set; }
        public double Distance { get; set; }
    }
}
