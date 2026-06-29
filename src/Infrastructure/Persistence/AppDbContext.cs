using Listably.Domain.Entities;
using Listably.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace Listably.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Enforce immutability for ComplianceCheck records (append-only audit log)
        foreach (var entry in ChangeTracker.Entries<ComplianceCheck>())
        {
            if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                throw new InvalidOperationException(
                    "ComplianceCheck records are immutable and cannot be modified or deleted.");
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<AgentAccount> AgentAccounts => Set<AgentAccount>();
    public DbSet<Description> Descriptions => Set<Description>();
    public DbSet<ComplianceCheck> ComplianceChecks => Set<ComplianceCheck>();
    public DbSet<MarketingKit> MarketingKits => Set<MarketingKit>();
    public DbSet<CmaDraft> CmaDrafts => Set<CmaDraft>();
    public DbSet<BrandTemplate> BrandTemplates => Set<BrandTemplate>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(new AuditInterceptor());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Listing>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ExternalMlsId).HasMaxLength(100).IsRequired();
            e.Property(x => x.PropertyData).HasColumnType("jsonb");
            e.Property(x => x.State).HasConversion<string>().HasMaxLength(50);
            e.HasIndex(x => new { x.TenantId, x.ExternalMlsId }).IsUnique();
        });

        modelBuilder.Entity<AgentAccount>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(50);
            e.Property(x => x.SubscriptionTier).HasMaxLength(50);
            e.Property(x => x.ExternalIdentityId).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Description>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Body).HasColumnType("text");
            e.Property(x => x.Highlights).HasColumnType("jsonb");
            e.Property(x => x.Language).HasMaxLength(20);
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(50);
        });

        modelBuilder.Entity<ComplianceCheck>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FlaggedTerms).HasColumnType("jsonb");
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            e.Property(x => x.CheckedBy).HasMaxLength(200);
        });

        modelBuilder.Entity<MarketingKit>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.SocialPosts).HasColumnType("jsonb");
            e.Property(x => x.EmailTemplate).HasColumnType("text");
        });

        modelBuilder.Entity<CmaDraft>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ComparableProperties).HasColumnType("jsonb");
            e.Property(x => x.MarketNotes).HasColumnType("text");
        });

        modelBuilder.Entity<BrandTemplate>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.PrimaryColor).HasMaxLength(7).IsRequired();
            e.Property(x => x.LogoUrl).HasMaxLength(500);
            e.Property(x => x.FontFamily).HasMaxLength(100);
            e.Property(x => x.Tone).HasMaxLength(100);
        });
    }
}
