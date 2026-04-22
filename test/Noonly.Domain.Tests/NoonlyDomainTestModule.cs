using Volo.Abp.Modularity;

namespace Noonly;

[DependsOn(
    typeof(NoonlyDomainModule),
    typeof(NoonlyTestBaseModule)
)]
public class NoonlyDomainTestModule : AbpModule
{

}
