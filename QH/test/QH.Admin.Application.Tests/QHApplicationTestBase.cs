using Volo.Abp.Modularity;

namespace QH.Admin;

public abstract class QHApplicationTestBase<TStartupModule> : QHTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
