using ApptechTask.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace ApptechTask.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class ApptechTaskController : AbpControllerBase
{
    protected ApptechTaskController()
    {
        LocalizationResource = typeof(ApptechTaskResource);
    }
}
