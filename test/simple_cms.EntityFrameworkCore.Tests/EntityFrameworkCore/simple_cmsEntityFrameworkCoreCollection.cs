using Xunit;

namespace simple_cms.EntityFrameworkCore;

[CollectionDefinition(simple_cmsTestConsts.CollectionDefinitionName)]
public class simple_cmsEntityFrameworkCoreCollection : ICollectionFixture<simple_cmsEntityFrameworkCoreFixture>
{

}
