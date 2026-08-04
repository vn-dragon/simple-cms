using simple_cms.Samples;
using Xunit;

namespace simple_cms.EntityFrameworkCore.Applications;

[Collection(simple_cmsTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<simple_cmsEntityFrameworkCoreTestModule>
{

}
