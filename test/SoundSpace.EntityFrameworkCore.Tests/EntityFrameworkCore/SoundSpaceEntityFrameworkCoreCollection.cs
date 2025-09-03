using Xunit;

namespace SoundSpace.EntityFrameworkCore;

[CollectionDefinition(SoundSpaceTestConsts.CollectionDefinitionName)]
public class SoundSpaceEntityFrameworkCoreCollection : ICollectionFixture<SoundSpaceEntityFrameworkCoreFixture>
{

}
