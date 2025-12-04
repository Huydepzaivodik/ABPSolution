using Volo.Abp.Modularity;

namespace QH;

public abstract class QHApplicationTestBase<TStartupModule> : QHTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
