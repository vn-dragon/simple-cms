using Microsoft.EntityFrameworkCore;
using simple_cms.Cms.Pages;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace simple_cms.Cms.EntityFrameworkCore;

public static class CmsDbContextModelCreatingExtensions
{
    /// <summary>
    /// Maps the CMS entities. Kept separate from the DbContext so the host can also
    /// fold this model into its own DbContext if it ever needs cross-module joins.
    /// </summary>
    public static void ConfigureCms(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<Page>(b =>
        {
            b.ToTable(CmsConsts.DbTablePrefix + "Pages", CmsConsts.DbSchema);

            // Maps the audit, soft-delete and tenant columns from the base class.
            b.ConfigureByConvention();

            b.Property(x => x.Title).IsRequired().HasMaxLength(PageConsts.MaxTitleLength);
            b.Property(x => x.Slug).IsRequired().HasMaxLength(PageConsts.MaxSlugLength);
            b.Property(x => x.Content).IsRequired().HasMaxLength(PageConsts.MaxContentLength);

            // Slugs are unique per tenant, enforced by the database as well as PageManager.
            b.HasIndex(x => new { x.TenantId, x.Slug }).IsUnique();

            // Serves the anonymous home-page lookup on a cache miss.
            b.HasIndex(x => new { x.TenantId, x.IsHomePage });
        });
    }
}
