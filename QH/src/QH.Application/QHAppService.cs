using QH.Localization;
using Volo.Abp.Application.Services;

namespace QH;

/* Inherit your application services from this class.
 */
public abstract class QHAppService : ApplicationService
{
    protected QHAppService()
    {
        LocalizationResource = typeof(QHResource);
    }
}
