using Volo.Abp.Settings;

namespace SoundSpace.Settings;

public class SoundSpaceSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(SoundSpaceSettings.MySetting1));
    }
}
