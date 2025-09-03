using System.Threading.Tasks;

namespace SoundSpace.Data;

public interface ISoundSpaceDbSchemaMigrator
{
    Task MigrateAsync();
}
