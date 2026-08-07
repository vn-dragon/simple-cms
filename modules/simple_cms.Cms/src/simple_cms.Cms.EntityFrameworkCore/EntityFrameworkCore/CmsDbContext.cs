using Microsoft.EntityFrameworkCore;
using simple_cms.Cms.Pages;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace simple_cms.Cms.EntityFrameworkCore;

/// <summary>
/// DbContext owned by the CMS plug-in. It shares the "Default" connection with the
/// host application but keeps its own model and migrations, so the plug-in stays
/// decoupled from the host's DbContext.
/// </summary>
[ConnectionStringName("Default")]
public class CmsDbContext : AbpDbContext<CmsDbContext>
{
    public DbSet<Page> Pages { get; set; } = null!;

    public CmsDbContext(DbContextOptions<CmsDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureCms();
    }
}
