using Listably.Domain.Common;

namespace Listably.Domain.Entities;

public class MarketingKit : AuditableEntity
{
    public Guid ListingId { get; set; }
    public Guid DescriptionId { get; set; }
    public string SocialPosts { get; set; } = "[]";
    public string EmailTemplate { get; set; } = string.Empty;
    public Guid? BrandTemplateId { get; set; }
    public DateTime GeneratedAt { get; set; }
}
