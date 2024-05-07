using MasterDetailDemo.Samples;
using Xunit;

namespace MasterDetailDemo.EntityFrameworkCore.Domains;

[Collection(MasterDetailDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<MasterDetailDemoEntityFrameworkCoreTestModule>
{

}
