using Noonly.Samples;
using Xunit;

namespace Noonly.EntityFrameworkCore.Domains;

[Collection(NoonlyTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<NoonlyEntityFrameworkCoreTestModule>
{

}
