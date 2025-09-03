using SoundSpace.Samples;
using Xunit;

namespace SoundSpace.EntityFrameworkCore.Domains;

[Collection(SoundSpaceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<SoundSpaceEntityFrameworkCoreTestModule>
{

}
