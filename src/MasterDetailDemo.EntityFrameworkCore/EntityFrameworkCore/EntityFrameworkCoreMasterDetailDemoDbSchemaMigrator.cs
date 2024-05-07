using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MasterDetailDemo.Data;
using Volo.Abp.DependencyInjection;

namespace MasterDetailDemo.EntityFrameworkCore;

public class EntityFrameworkCoreMasterDetailDemoDbSchemaMigrator
    : IMasterDetailDemoDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreMasterDetailDemoDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the MasterDetailDemoDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<MasterDetailDemoDbContext>()
            .Database
            .MigrateAsync();
    }
}
