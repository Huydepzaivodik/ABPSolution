using Volo.Abp.Modularity;

namespace QH.Admin;

[DependsOn(
    typeof(QHAdminApplicationModule),
    typeof(QHDomainTestModule)
)]
public class QHApplicationTestModule : AbpModule
{

}
