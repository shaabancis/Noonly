using Volo.Abp.Settings;

namespace Noonly.Settings;

public class NoonlySettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(NoonlySettings.MySetting1));
    }
}
