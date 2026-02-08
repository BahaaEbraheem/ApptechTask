using Volo.Abp.Modularity;

namespace ApptechTask;

[DependsOn(
    typeof(ApptechTaskApplicationModule),
    typeof(ApptechTaskDomainTestModule)
)]
public class ApptechTaskApplicationTestModule : AbpModule
{

}
