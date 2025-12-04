using System.Threading.Tasks;

namespace QH.Data;

public interface IQHDbSchemaMigrator
{
    Task MigrateAsync();
}
