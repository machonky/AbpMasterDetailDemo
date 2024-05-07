using Volo.Abp.Modularity;

namespace MasterDetailDemo;

/* Inherit from this class for your domain layer tests. */
public abstract class MasterDetailDemoDomainTestBase<TStartupModule> : MasterDetailDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
