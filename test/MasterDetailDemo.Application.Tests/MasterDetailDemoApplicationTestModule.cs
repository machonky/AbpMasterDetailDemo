using Volo.Abp.Modularity;

namespace MasterDetailDemo;

[DependsOn(
    typeof(MasterDetailDemoApplicationModule),
    typeof(MasterDetailDemoDomainTestModule)
)]
public class MasterDetailDemoApplicationTestModule : AbpModule
{

}
