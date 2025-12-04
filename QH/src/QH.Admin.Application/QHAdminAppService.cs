using QH.Localization;
using Volo.Abp.Application.Services;

namespace QH.Admin;

/* Inherit your application services from this class.
 */
public abstract class QHAdminAppService : ApplicationService
{
    protected QHAdminAppService()
    {
        LocalizationResource = typeof(QHResource);
    }
}
