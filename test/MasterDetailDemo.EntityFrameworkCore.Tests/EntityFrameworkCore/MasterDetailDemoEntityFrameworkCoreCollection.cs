using Xunit;

namespace MasterDetailDemo.EntityFrameworkCore;

[CollectionDefinition(MasterDetailDemoTestConsts.CollectionDefinitionName)]
public class MasterDetailDemoEntityFrameworkCoreCollection : ICollectionFixture<MasterDetailDemoEntityFrameworkCoreFixture>
{

}
