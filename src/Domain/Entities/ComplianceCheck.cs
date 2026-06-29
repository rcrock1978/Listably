using Listably.Domain.Common;
using Listably.Domain.Enums;

namespace Listably.Domain.Entities;

public class ComplianceCheck : AuditableEntity
{
    public Guid ListingId { get; set; }
    public Guid? DescriptionId { get; set; }
    public ComplianceStatus Status { get; set; }
    public string FlaggedTerms { get; set; } = "[]";
    public DateTime CheckedAt { get; set; }
    public string CheckedBy { get; set; } = string.Empty;
}
