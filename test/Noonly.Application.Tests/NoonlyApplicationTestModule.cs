using Volo.Abp.Modularity;

namespace Noonly;

[DependsOn(
    typeof(NoonlyApplicationModule),
    typeof(NoonlyDomainTestModule)
)]
public class NoonlyApplicationTestModule : AbpModule
{

}
