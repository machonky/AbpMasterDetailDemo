using MasterDetailDemo.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace MasterDetailDemo.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(MasterDetailDemoEntityFrameworkCoreModule),
    typeof(MasterDetailDemoApplicationContractsModule)
    )]
public class MasterDetailDemoDbMigratorModule : AbpModule
{
}
