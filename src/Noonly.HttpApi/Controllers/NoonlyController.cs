using Noonly.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Noonly.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class NoonlyController : AbpControllerBase
{
    protected NoonlyController()
    {
        LocalizationResource = typeof(NoonlyResource);
    }
}
