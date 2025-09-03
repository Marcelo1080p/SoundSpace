using Volo.Abp.Modularity;

namespace SoundSpace;

[DependsOn(
    typeof(SoundSpaceDomainModule),
    typeof(SoundSpaceTestBaseModule)
)]
public class SoundSpaceDomainTestModule : AbpModule
{

}
