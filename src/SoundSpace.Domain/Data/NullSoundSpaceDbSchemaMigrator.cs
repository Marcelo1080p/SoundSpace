using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace SoundSpace.Data;

/* This is used if database provider does't define
 * ISoundSpaceDbSchemaMigrator implementation.
 */
public class NullSoundSpaceDbSchemaMigrator : ISoundSpaceDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
