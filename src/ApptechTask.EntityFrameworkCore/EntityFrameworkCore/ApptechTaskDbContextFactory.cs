using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ApptechTask.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class ApptechTaskDbContextFactory : IDesignTimeDbContextFactory<ApptechTaskDbContext>
{
    public ApptechTaskDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        ApptechTaskEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<ApptechTaskDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new ApptechTaskDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../ApptechTask.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
