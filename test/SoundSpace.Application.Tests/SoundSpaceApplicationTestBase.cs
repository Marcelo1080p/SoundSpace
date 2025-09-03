using Volo.Abp.Modularity;

namespace SoundSpace;

public abstract class SoundSpaceApplicationTestBase<TStartupModule> : SoundSpaceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
