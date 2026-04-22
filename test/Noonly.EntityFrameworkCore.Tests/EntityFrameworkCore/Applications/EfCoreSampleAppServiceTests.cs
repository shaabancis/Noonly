using Noonly.Samples;
using Xunit;

namespace Noonly.EntityFrameworkCore.Applications;

[Collection(NoonlyTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<NoonlyEntityFrameworkCoreTestModule>
{

}
