using Microsoft.EntityFrameworkCore;
using Volo.Abp;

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

        /* CMS entities are mapped here as they are added. */
    }
}
