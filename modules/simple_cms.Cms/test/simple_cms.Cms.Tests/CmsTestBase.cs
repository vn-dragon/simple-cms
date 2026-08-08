using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.Modularity;
using Volo.Abp.Testing;
using Volo.Abp.Uow;

namespace simple_cms.Cms;

public abstract class CmsTestBase<TStartupModule> : AbpIntegratedTest<TStartupModule>
    where TStartupModule : IAbpModule
{
    protected override void SetAbpApplicationCreationOptions(AbpApplicationCreationOptions options)
    {
        options.UseAutofac();
    }

    /// <summary>
    /// Runs the action inside its own unit of work, so writes are committed before the
    /// next assertion reads them back — the same lifetime a real HTTP request gets.
    /// </summary>
    protected virtual async Task WithUnitOfWorkAsync(Func<Task> action)
    {
        using var scope = ServiceProvider.CreateScope();
        var uowManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();

        using var uow = uowManager.Begin(new AbpUnitOfWorkOptions(), requiresNew: true);

        await action();

        await uow.CompleteAsync();
    }

    protected virtual async Task<TResult> WithUnitOfWorkAsync<TResult>(Func<Task<TResult>> func)
    {
        using var scope = ServiceProvider.CreateScope();
        var uowManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();

        using var uow = uowManager.Begin(new AbpUnitOfWorkOptions(), requiresNew: true);

        var result = await func();

        await uow.CompleteAsync();

        return result;
    }
}
