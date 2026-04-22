using Volo.Abp.Modularity;

namespace Noonly;

public abstract class NoonlyApplicationTestBase<TStartupModule> : NoonlyTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
