using Volo.Abp.Modularity;

namespace QH;

/* Inherit from this class for your domain layer tests. */
public abstract class QHDomainTestBase<TStartupModule> : QHTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
