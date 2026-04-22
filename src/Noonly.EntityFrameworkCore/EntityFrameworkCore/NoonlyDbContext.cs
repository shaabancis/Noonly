using Microsoft.EntityFrameworkCore;
using Noonly.Agents;
using Noonly.Collections;
using Noonly.Documents;
using Noonly.Pipelines;
using Noonly.Skills;
using Noonly.Spaces;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace Noonly.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class NoonlyDbContext :
    AbpDbContext<NoonlyDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    public DbSet<Space> Spaces { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<Collection> Collections { get; set; }
    public DbSet<CollectionDocument> CollectionDocuments { get; set; }
    public DbSet<Pipeline> Pipelines { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<Agent> Agents { get; set; }

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public NoonlyDbContext(DbContextOptions<NoonlyDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own tables/entities inside here */

        builder.Entity<Space>(b =>
        {
            b.ToTable(NoonlyConsts.DbTablePrefix + "Spaces", NoonlyConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.HasIndex(x => new { x.TenantId, x.Name });
        });

        builder.Entity<Document>(b =>
        {
            b.ToTable(NoonlyConsts.DbTablePrefix + "Documents", NoonlyConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(512);
            b.Property(x => x.ContentType).HasMaxLength(256);
            b.Property(x => x.ContentHash).HasMaxLength(128);
            b.Property(x => x.BlobName).HasMaxLength(512);
            b.Property(x => x.LanguageCode).HasMaxLength(10);
            b.HasIndex(x => new { x.TenantId, x.SpaceId, x.Status });
        });

        builder.Entity<Collection>(b =>
        {
            b.ToTable(NoonlyConsts.DbTablePrefix + "Collections", NoonlyConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.HasIndex(x => new { x.TenantId, x.SpaceId });
        });

        builder.Entity<CollectionDocument>(b =>
        {
            b.ToTable(NoonlyConsts.DbTablePrefix + "CollectionDocuments", NoonlyConsts.DbSchema);
            b.ConfigureByConvention();
            b.HasIndex(x => new { x.CollectionId, x.DocumentId }).IsUnique();
        });

        builder.Entity<Pipeline>(b =>
        {
            b.ToTable(NoonlyConsts.DbTablePrefix + "Pipelines", NoonlyConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.HasIndex(x => new { x.TenantId, x.SpaceId });
        });

        builder.Entity<Skill>(b =>
        {
            b.ToTable(NoonlyConsts.DbTablePrefix + "Skills", NoonlyConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.Property(x => x.ModelIdentifier).HasMaxLength(512);
            b.HasIndex(x => new { x.TenantId, x.Type });
        });

        builder.Entity<Agent>(b =>
        {
            b.ToTable(NoonlyConsts.DbTablePrefix + "Agents", NoonlyConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(256);
            b.HasIndex(x => x.TenantId);
        });
    }
}
