using ApptechTask.Localization;
using Volo.Abp.Application.Services;

namespace ApptechTask;

/* Inherit your application services from this class.
 */
public abstract class ApptechTaskAppService : ApplicationService
{
    protected ApptechTaskAppService()
    {
        LocalizationResource = typeof(ApptechTaskResource);
    }
}
