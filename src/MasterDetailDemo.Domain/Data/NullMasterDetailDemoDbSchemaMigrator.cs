using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace MasterDetailDemo.Data;

/* This is used if database provider does't define
 * IMasterDetailDemoDbSchemaMigrator implementation.
 */
public class NullMasterDetailDemoDbSchemaMigrator : IMasterDetailDemoDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
