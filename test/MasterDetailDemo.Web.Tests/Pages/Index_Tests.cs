using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace MasterDetailDemo.Pages;

public class Index_Tests : MasterDetailDemoWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
