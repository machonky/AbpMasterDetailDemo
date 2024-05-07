using System.Threading.Tasks;

namespace MasterDetailDemo.Data;

public interface IMasterDetailDemoDbSchemaMigrator
{
    Task MigrateAsync();
}
