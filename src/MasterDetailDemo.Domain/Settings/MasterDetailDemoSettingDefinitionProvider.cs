using Volo.Abp.Settings;

namespace MasterDetailDemo.Settings;

public class MasterDetailDemoSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(MasterDetailDemoSettings.MySetting1));
    }
}
