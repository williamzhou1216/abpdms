using Microsoft.Extensions.Localization;
using VyungAbpDMS.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace VyungAbpDMS;

[Dependency(ReplaceServices = true)]
public class VyungAbpDMSBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<VyungAbpDMSResource> _localizer;

    public VyungAbpDMSBrandingProvider(IStringLocalizer<VyungAbpDMSResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}