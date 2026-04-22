using Microsoft.Extensions.Localization;
using Noonly.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Noonly;

[Dependency(ReplaceServices = true)]
public class NoonlyBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<NoonlyResource> _localizer;

    public NoonlyBrandingProvider(IStringLocalizer<NoonlyResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
