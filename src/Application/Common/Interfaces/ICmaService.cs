using Listably.Domain.Common;

namespace Listably.Application.Common.Interfaces;

public sealed record CmaRequest
{
    public Guid ListingId { get; set; }
    public string PropertyData { get; set; } = "{}";
    public string Location { get; set; } = string.Empty;
}

public sealed record CmaResponse
{
    public List<ComparableProperty> ComparableProperties { get; set; } = [];
    public decimal SuggestedPriceRangeLow { get; set; }
    public decimal SuggestedPriceRangeHigh { get; set; }
    public string MarketNotes { get; set; } = string.Empty;
}

public sealed record ComparableProperty
{
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Sqft { get; set; }
    public double Distance { get; set; }
}

public interface ICmaService
{
    Task<Result<CmaResponse>> GenerateAsync(CmaRequest request, CancellationToken ct = default);
}
