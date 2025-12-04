using Volo.Abp.Modularity;

namespace QH;

[DependsOn(
    typeof(QHDomainModule),
    typeof(QHTestBaseModule)
)]
public class QHDomainTestModule : AbpModule
{

}
