using Listably.Domain.Common;
using Listably.Domain.Enums;

namespace Listably.Domain.Entities;

public class AgentAccount : AuditableEntity
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AgentRole Role { get; set; }
    public Guid BrokerageId { get; set; }
    public string SubscriptionTier { get; set; } = string.Empty;
    public Guid? BrandTemplateId { get; set; }
    public string ExternalIdentityId { get; set; } = string.Empty;
}
