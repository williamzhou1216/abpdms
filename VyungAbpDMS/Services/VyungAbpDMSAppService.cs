using Volo.Abp.Application.Services;
using VyungAbpDMS.Localization;

namespace VyungAbpDMS.Services;

/* Inherit your application services from this class. */
public abstract class VyungAbpDMSAppService : ApplicationService
{
    protected VyungAbpDMSAppService()
    {
        LocalizationResource = typeof(VyungAbpDMSResource);
    }
}