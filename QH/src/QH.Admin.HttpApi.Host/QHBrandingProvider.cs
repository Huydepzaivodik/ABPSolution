using Microsoft.Extensions.Localization;
using QH.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace QH.Admin;

[Dependency(ReplaceServices = true)]
public class QHBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<QHResource> _localizer;

    public QHBrandingProvider(IStringLocalizer<QHResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
