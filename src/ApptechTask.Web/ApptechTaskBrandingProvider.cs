using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using ApptechTask.Localization;

namespace ApptechTask.Web;

[Dependency(ReplaceServices = true)]
public class ApptechTaskBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ApptechTaskResource> _localizer;

    public ApptechTaskBrandingProvider(IStringLocalizer<ApptechTaskResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
