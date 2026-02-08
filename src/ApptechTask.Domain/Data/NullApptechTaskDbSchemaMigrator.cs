using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace ApptechTask.Data;

/* This is used if database provider does't define
 * IApptechTaskDbSchemaMigrator implementation.
 */
public class NullApptechTaskDbSchemaMigrator : IApptechTaskDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
