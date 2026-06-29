using Listably.Domain.Common;

namespace Listably.Domain.Entities;

public class BrandTemplate : AuditableEntity
{
    public Guid BrokerageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PrimaryColor { get; set; } = string.Empty;
    public string? SecondaryColor { get; set; }
    public string? LogoUrl { get; set; }
    public string? FontFamily { get; set; }
    public string? Tone { get; set; }
    public bool IsDefault { get; set; }
}
