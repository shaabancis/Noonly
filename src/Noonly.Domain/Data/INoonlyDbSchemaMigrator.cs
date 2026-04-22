using System.Threading.Tasks;

namespace Noonly.Data;

public interface INoonlyDbSchemaMigrator
{
    Task MigrateAsync();
}
