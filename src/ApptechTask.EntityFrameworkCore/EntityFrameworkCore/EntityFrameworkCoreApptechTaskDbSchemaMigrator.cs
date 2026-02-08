using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ApptechTask.Data;
using Volo.Abp.DependencyInjection;

namespace ApptechTask.EntityFrameworkCore;

public class EntityFrameworkCoreApptechTaskDbSchemaMigrator
    : IApptechTaskDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreApptechTaskDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the ApptechTaskDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<ApptechTaskDbContext>()
            .Database
            .MigrateAsync();
    }
}
