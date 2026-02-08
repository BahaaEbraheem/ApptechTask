using Volo.Abp.Modularity;

namespace ApptechTask;

[DependsOn(
    typeof(ApptechTaskDomainModule),
    typeof(ApptechTaskTestBaseModule)
)]
public class ApptechTaskDomainTestModule : AbpModule
{

}
