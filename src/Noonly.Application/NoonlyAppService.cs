using System;
using System.Collections.Generic;
using System.Text;
using Noonly.Localization;
using Volo.Abp.Application.Services;

namespace Noonly;

/* Inherit your application services from this class.
 */
public abstract class NoonlyAppService : ApplicationService
{
    protected NoonlyAppService()
    {
        LocalizationResource = typeof(NoonlyResource);
    }
}
