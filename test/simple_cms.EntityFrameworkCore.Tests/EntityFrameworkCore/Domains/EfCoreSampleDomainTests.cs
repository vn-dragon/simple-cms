using simple_cms.Samples;
using Xunit;

namespace simple_cms.EntityFrameworkCore.Domains;

[Collection(simple_cmsTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<simple_cmsEntityFrameworkCoreTestModule>
{

}
