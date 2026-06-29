using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Listably.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgentAccounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BrokerageId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubscriptionTier = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BrandTemplateId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExternalIdentityId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgentAccounts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BrandTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BrokerageId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PrimaryColor = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    SecondaryColor = table.Column<string>(type: "text", nullable: true),
                    LogoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FontFamily = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Tone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrandTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CmaDrafts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    ComparableProperties = table.Column<string>(type: "jsonb", nullable: false),
                    SuggestedPriceRangeLow = table.Column<decimal>(type: "numeric", nullable: false),
                    SuggestedPriceRangeHigh = table.Column<decimal>(type: "numeric", nullable: false),
                    MarketNotes = table.Column<string>(type: "text", nullable: false),
                    GeneratedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CmaDrafts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ComplianceChecks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    DescriptionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlaggedTerms = table.Column<string>(type: "jsonb", nullable: false),
                    CheckedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CheckedBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplianceChecks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Descriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    Highlights = table.Column<string>(type: "jsonb", nullable: false),
                    Language = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsCompliant = table.Column<bool>(type: "boolean", nullable: false),
                    ComplianceCheckId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Descriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Listings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AgentAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalMlsId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PropertyData = table.Column<string>(type: "jsonb", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    BrandTemplateId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Listings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MarketingKits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListingId = table.Column<Guid>(type: "uuid", nullable: false),
                    DescriptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SocialPosts = table.Column<string>(type: "jsonb", nullable: false),
                    EmailTemplate = table.Column<string>(type: "text", nullable: false),
                    BrandTemplateId = table.Column<Guid>(type: "uuid", nullable: true),
                    GeneratedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketingKits", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgentAccounts_Email",
                table: "AgentAccounts",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Listings_TenantId_ExternalMlsId",
                table: "Listings",
                columns: new[] { "TenantId", "ExternalMlsId" },
                unique: true);

            // Row-Level Security for multi-tenant isolation
            migrationBuilder.Sql("ALTER TABLE \"Listings\" ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE \"AgentAccounts\" ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE \"Descriptions\" ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE \"ComplianceChecks\" ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE \"CmaDrafts\" ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE \"MarketingKits\" ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE \"BrandTemplates\" ENABLE ROW LEVEL SECURITY;");

            // RLS policy for Listings (has direct TenantId column)
            migrationBuilder.Sql(@"
                CREATE POLICY tenant_isolation_listings ON ""Listings""
                USING (""TenantId"" = current_setting('app.tenant_id')::uuid);");

            // RLS policies for child tables filter through their Listing relationship
            // Descriptions join through ListingId
            migrationBuilder.Sql(@"
                CREATE POLICY tenant_isolation_descriptions ON ""Descriptions""
                USING (""ListingId"" IN (
                    SELECT ""Id"" FROM ""Listings""
                    WHERE ""TenantId"" = current_setting('app.tenant_id')::uuid));");

            // ComplianceChecks join through ListingId
            migrationBuilder.Sql(@"
                CREATE POLICY tenant_isolation_compliance ON ""ComplianceChecks""
                USING (""ListingId"" IN (
                    SELECT ""Id"" FROM ""Listings""
                    WHERE ""TenantId"" = current_setting('app.tenant_id')::uuid));");

            // CmaDrafts join through ListingId
            migrationBuilder.Sql(@"
                CREATE POLICY tenant_isolation_cma ON ""CmaDrafts""
                USING (""ListingId"" IN (
                    SELECT ""Id"" FROM ""Listings""
                    WHERE ""TenantId"" = current_setting('app.tenant_id')::uuid));");

            // MarketingKits join through ListingId
            migrationBuilder.Sql(@"
                CREATE POLICY tenant_isolation_marketing ON ""MarketingKits""
                USING (""ListingId"" IN (
                    SELECT ""Id"" FROM ""Listings""
                    WHERE ""TenantId"" = current_setting('app.tenant_id')::uuid));");

            // AgentAccounts filtered by brokerage
            migrationBuilder.Sql(@"
                CREATE POLICY tenant_isolation_agents ON ""AgentAccounts""
                USING (""BrokerageId"" = current_setting('app.tenant_id')::uuid);");

            // BrandTemplates filtered by BrokerageId
            migrationBuilder.Sql(@"
                CREATE POLICY tenant_isolation_templates ON ""BrandTemplates""
                USING (""BrokerageId"" = current_setting('app.tenant_id')::uuid);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop RLS policies
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation_listings ON \"Listings\";");
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation_descriptions ON \"Descriptions\";");
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation_compliance ON \"ComplianceChecks\";");
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation_cma ON \"CmaDrafts\";");
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation_marketing ON \"MarketingKits\";");
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation_agents ON \"AgentAccounts\";");
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation_templates ON \"BrandTemplates\";");

            // Disable RLS
            foreach (var table in new[] { "Listings", "AgentAccounts", "Descriptions",
                "ComplianceChecks", "CmaDrafts", "MarketingKits", "BrandTemplates" })
            {
                migrationBuilder.Sql($"ALTER TABLE \"{table}\" DISABLE ROW LEVEL SECURITY;");
            }

            migrationBuilder.DropTable(
                name: "AgentAccounts");

            migrationBuilder.DropTable(
                name: "BrandTemplates");

            migrationBuilder.DropTable(
                name: "CmaDrafts");

            migrationBuilder.DropTable(
                name: "ComplianceChecks");

            migrationBuilder.DropTable(
                name: "Descriptions");

            migrationBuilder.DropTable(
                name: "Listings");

            migrationBuilder.DropTable(
                name: "MarketingKits");
        }
    }
}
