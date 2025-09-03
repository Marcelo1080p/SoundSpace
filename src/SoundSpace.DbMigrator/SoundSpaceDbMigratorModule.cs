using SoundSpace.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace SoundSpace.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(SoundSpaceEntityFrameworkCoreModule),
    typeof(SoundSpaceApplicationContractsModule)
)]
public class SoundSpaceDbMigratorModule : AbpModule
{
}
