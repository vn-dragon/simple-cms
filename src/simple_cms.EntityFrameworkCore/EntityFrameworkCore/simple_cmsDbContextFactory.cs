using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace simple_cms.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class simple_cmsDbContextFactory : IDesignTimeDbContextFactory<simple_cmsDbContext>
{
    public simple_cmsDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        simple_cmsEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<simple_cmsDbContext>()
            .UseSqlite(configuration.GetConnectionString("Default"));
        
        return new simple_cmsDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../simple_cms.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
