using Volo.Abp.Modularity;

namespace SoundSpace;

[DependsOn(
    typeof(SoundSpaceApplicationModule),
    typeof(SoundSpaceDomainTestModule)
)]
public class SoundSpaceApplicationTestModule : AbpModule
{

}
