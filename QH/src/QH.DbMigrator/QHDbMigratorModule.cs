using QH.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace QH.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(QHEntityFrameworkCoreModule),
    typeof(QHApplicationContractsModule)
)]
public class QHDbMigratorModule : AbpModule
{
}
