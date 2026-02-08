using System.Threading.Tasks;

namespace ApptechTask.Data;

public interface IApptechTaskDbSchemaMigrator
{
    Task MigrateAsync();
}
