using SoundSpace.Samples;
using Xunit;

namespace SoundSpace.EntityFrameworkCore.Applications;

[Collection(SoundSpaceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<SoundSpaceEntityFrameworkCoreTestModule>
{

}
