using Volo.Abp.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace VyungAbpDMS.Data;

public class VyungAbpDMSDbSchemaMigrator : ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public VyungAbpDMSDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        
        /* We intentionally resolving the VyungAbpDMSDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<VyungAbpDMSDbContext>()
            .Database
            .MigrateAsync();

    }
}
