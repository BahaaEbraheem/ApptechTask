using Volo.Abp.Modularity;

namespace ApptechTask;

public abstract class ApptechTaskApplicationTestBase<TStartupModule> : ApptechTaskTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
