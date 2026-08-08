using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using simple_cms.Data;
using Serilog;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Modularity.PlugIns;

namespace simple_cms.DbMigrator;

public class DbMigratorHostedService : IHostedService
{
    private readonly IHostApplicationLifetime _hostApplicationLifetime;
    private readonly IConfiguration _configuration;

    public DbMigratorHostedService(IHostApplicationLifetime hostApplicationLifetime, IConfiguration configuration)
    {
        _hostApplicationLifetime = hostApplicationLifetime;
        _configuration = configuration;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using (var application = await AbpApplicationFactory.CreateAsync<simple_cmsDbMigratorModule>(options =>
        {
           options.Services.ReplaceConfiguration(_configuration);
           options.UseAutofac();
           options.Services.AddLogging(c => c.AddSerilog());
           options.AddDataMigrationEnvironment();
           /* Plug-ins must be loaded here too, otherwise their migrations never run and
            * their permissions are unknown to the seeder — so nobody could be granted them.
            * Unlike the host we load specific assemblies rather than the whole folder: the
            * migrator has no Application layer, so it cannot resolve the ABP packages the
            * plug-in's app services need. Every assembly in the chain is listed explicitly,
            * because AddFiles loads only what it is given — unlike AddFolder, it will not
            * find a dependency sitting next to it. These four cover schema and permissions. */
           options.PlugInSources.AddFiles(
               Path.Combine(GetPlugInsFolder(), "simple_cms.Cms.Domain.Shared.dll"),
               Path.Combine(GetPlugInsFolder(), "simple_cms.Cms.Domain.dll"),
               Path.Combine(GetPlugInsFolder(), "simple_cms.Cms.Application.Contracts.dll"),
               Path.Combine(GetPlugInsFolder(), "simple_cms.Cms.EntityFrameworkCore.dll"));
        }))
        {
            await application.InitializeAsync();

            await application
                .ServiceProvider
                .GetRequiredService<simple_cmsDbMigrationService>()
                .MigrateAsync();

            await application.ShutdownAsync();

            _hostApplicationLifetime.StopApplication();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private string GetPlugInsFolder()
    {
        var configured = _configuration["App:PlugInsFolder"] ?? "../../plugins";

        return Path.GetFullPath(configured, Directory.GetCurrentDirectory());
    }
}
