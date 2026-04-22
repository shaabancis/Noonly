using Volo.Abp.Modularity;

namespace Noonly;

/* Inherit from this class for your domain layer tests. */
public abstract class NoonlyDomainTestBase<TStartupModule> : NoonlyTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
