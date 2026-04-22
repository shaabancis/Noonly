using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Noonly.Data;

/* This is used if database provider does't define
 * INoonlyDbSchemaMigrator implementation.
 */
public class NullNoonlyDbSchemaMigrator : INoonlyDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
