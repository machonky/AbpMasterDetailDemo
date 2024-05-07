using MasterDetailDemo.Samples;
using Xunit;

namespace MasterDetailDemo.EntityFrameworkCore.Applications;

[Collection(MasterDetailDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<MasterDetailDemoEntityFrameworkCoreTestModule>
{

}
