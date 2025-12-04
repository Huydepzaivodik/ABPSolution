using QH.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace QH.Admin.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class QHController : AbpControllerBase
{
    protected QHController()
    {
        LocalizationResource = typeof(QHResource);
    }
}
