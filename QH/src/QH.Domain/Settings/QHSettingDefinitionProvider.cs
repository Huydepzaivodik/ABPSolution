using Volo.Abp.Settings;

namespace QH.Settings;

public class QHSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(QHSettings.MySetting1));
    }
}
