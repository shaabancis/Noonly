using Noonly.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Noonly.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(NoonlyEntityFrameworkCoreModule),
    typeof(NoonlyApplicationContractsModule)
    )]
public class NoonlyDbMigratorModule : AbpModule
{
}
