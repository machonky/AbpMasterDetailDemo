using Volo.Abp.Modularity;

namespace MasterDetailDemo;

[DependsOn(
    typeof(MasterDetailDemoDomainModule),
    typeof(MasterDetailDemoTestBaseModule)
)]
public class MasterDetailDemoDomainTestModule : AbpModule
{

}
