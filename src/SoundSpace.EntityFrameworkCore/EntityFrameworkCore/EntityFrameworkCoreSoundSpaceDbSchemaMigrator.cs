using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SoundSpace.Data;
using Volo.Abp.DependencyInjection;

namespace SoundSpace.EntityFrameworkCore;

public class EntityFrameworkCoreSoundSpaceDbSchemaMigrator
    : ISoundSpaceDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreSoundSpaceDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the SoundSpaceDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<SoundSpaceDbContext>()
            .Database
            .MigrateAsync();
    }
}
