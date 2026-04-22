using Xunit;

namespace Noonly.EntityFrameworkCore;

[CollectionDefinition(NoonlyTestConsts.CollectionDefinitionName)]
public class NoonlyEntityFrameworkCoreCollection : ICollectionFixture<NoonlyEntityFrameworkCoreFixture>
{

}
