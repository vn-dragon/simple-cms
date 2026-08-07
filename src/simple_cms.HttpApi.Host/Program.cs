using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Volo.Abp.Modularity.PlugIns;

namespace simple_cms;

public class Program
{
    public async static Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Async(c => c.File("Logs/logs.txt"))
            .WriteTo.Async(c => c.Console())
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting simple_cms.HttpApi.Host.");
            var builder = WebApplication.CreateBuilder(args);
            builder.Host
                .AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog((context, services, loggerConfiguration) =>
                {
                    loggerConfiguration
                        .ReadFrom.Configuration(context.Configuration)
                        .ReadFrom.Services(services)
                        .WriteTo.Async(c => c.AbpStudio(services));
                });
            await builder.AddApplicationAsync<simple_cmsHttpApiHostModule>(options =>
            {
                options.PlugInSources.AddFolder(GetPlugInsFolder(builder));
            });
            var app = builder.Build();
            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
            {
                throw;
            }

            Log.Fatal(ex, "Host terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    /// <summary>
    /// Resolves the folder ABP scans for plug-in modules. The CMS feature lives there
    /// as loose assemblies; the host has no compile-time reference to it.
    /// </summary>
    private static string GetPlugInsFolder(WebApplicationBuilder builder)
    {
        var configured = builder.Configuration["App:PlugInsFolder"] ?? "../../plugins";
        var folder = Path.GetFullPath(configured, builder.Environment.ContentRootPath);

        Log.Information("Loading plug-in modules from {PlugInsFolder}.", folder);

        return folder;
    }
}
