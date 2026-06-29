using Listably.Domain.Common;
using Listably.Domain.Enums;

namespace Listably.Domain.Entities;

public class Description : AuditableEntity
{
    public Guid ListingId { get; set; }
    public int VersionNumber { get; set; } = 1;
    public string Body { get; set; } = string.Empty;
    public string Highlights { get; set; } = "[]";
    public string Language { get; set; } = "en-US";
    public DescriptionSource Source { get; set; }
    public bool IsCompliant { get; set; }
    public Guid? ComplianceCheckId { get; set; }
}
