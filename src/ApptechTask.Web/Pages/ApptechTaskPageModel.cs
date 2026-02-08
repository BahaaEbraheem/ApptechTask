using ApptechTask.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace ApptechTask.Web.Pages;

public abstract class ApptechTaskPageModel : AbpPageModel
{
    protected ApptechTaskPageModel()
    {
        LocalizationResourceType = typeof(ApptechTaskResource);
    }
}
