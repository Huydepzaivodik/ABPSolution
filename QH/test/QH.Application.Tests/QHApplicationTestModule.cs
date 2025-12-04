using Volo.Abp.Modularity;

namespace QH;

[DependsOn(
    typeof(QHApplicationModule),
    typeof(QHDomainTestModule)
)]
public class QHApplicationTestModule : AbpModule
{

}
