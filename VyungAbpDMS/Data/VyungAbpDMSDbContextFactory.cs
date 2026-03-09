using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VyungAbpDMS.Data;

public class VyungAbpDMSDbContextFactory : IDesignTimeDbContextFactory<VyungAbpDMSDbContext>
{
    public VyungAbpDMSDbContext CreateDbContext(string[] args)
    {
        VyungAbpDMSGlobalFeatureConfigurator.Configure();
        VyungAbpDMSModuleExtensionConfigurator.Configure();

        VyungAbpDMSEfCoreEntityExtensionMappings.Configure();
        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<VyungAbpDMSDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));

        return new VyungAbpDMSDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}