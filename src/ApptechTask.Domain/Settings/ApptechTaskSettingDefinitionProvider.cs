using Volo.Abp.Settings;

namespace ApptechTask.Settings;

public class ApptechTaskSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(ApptechTaskSettings.MySetting1));
    }
}
