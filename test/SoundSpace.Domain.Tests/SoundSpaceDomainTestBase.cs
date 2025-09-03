using Volo.Abp.Modularity;

namespace SoundSpace;

/* Inherit from this class for your domain layer tests. */
public abstract class SoundSpaceDomainTestBase<TStartupModule> : SoundSpaceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
