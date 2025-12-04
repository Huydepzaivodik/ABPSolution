using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace QH.Data;

/* This is used if database provider does't define
 * IQHDbSchemaMigrator implementation.
 */
public class NullQHDbSchemaMigrator : IQHDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
