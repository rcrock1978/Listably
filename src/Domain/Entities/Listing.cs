using Listably.Domain.Common;
using Listably.Domain.Enums;

namespace Listably.Domain.Entities;

public class Listing : AuditableEntity
{
    public Guid AgentAccountId { get; set; }
    public Guid TenantId { get; set; }
    public string ExternalMlsId { get; set; } = string.Empty;
    public ListingState State { get; set; } = ListingState.Draft;
    public string PropertyData { get; set; } = "{}";
    public int Version { get; set; } = 1;
    public Guid? BrandTemplateId { get; set; }
}
