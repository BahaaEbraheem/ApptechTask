using Volo.Abp.Modularity;

namespace ApptechTask;

/* Inherit from this class for your domain layer tests. */
public abstract class ApptechTaskDomainTestBase<TStartupModule> : ApptechTaskTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
