using ApptechTask.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace ApptechTask.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(ApptechTaskEntityFrameworkCoreModule),
    typeof(ApptechTaskApplicationContractsModule)
)]
public class ApptechTaskDbMigratorModule : AbpModule
{
}
