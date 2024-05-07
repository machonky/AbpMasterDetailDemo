using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace MasterDetailDemo.Web;

[Dependency(ReplaceServices = true)]
public class MasterDetailDemoBrandingProvider : DefaultBrandingProvider
{
    public override string AppName => "MasterDetailDemo";
}
