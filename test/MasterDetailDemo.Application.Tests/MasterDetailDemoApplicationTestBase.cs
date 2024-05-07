using Volo.Abp.Modularity;

namespace MasterDetailDemo;

public abstract class MasterDetailDemoApplicationTestBase<TStartupModule> : MasterDetailDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
