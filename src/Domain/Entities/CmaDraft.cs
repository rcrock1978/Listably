using Listably.Domain.Common;

namespace Listably.Domain.Entities;

public class CmaDraft : AuditableEntity
{
    public Guid ListingId { get; set; }
    public string ComparableProperties { get; set; } = "[]";
    public decimal SuggestedPriceRangeLow { get; set; }
    public decimal SuggestedPriceRangeHigh { get; set; }
    public string MarketNotes { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
}
