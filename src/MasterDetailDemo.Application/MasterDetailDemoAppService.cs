using System;
using System.Collections.Generic;
using System.Text;
using MasterDetailDemo.Localization;
using Volo.Abp.Application.Services;

namespace MasterDetailDemo;

/* Inherit your application services from this class.
 */
public abstract class MasterDetailDemoAppService : ApplicationService
{
    protected MasterDetailDemoAppService()
    {
        LocalizationResource = typeof(MasterDetailDemoResource);
    }
}
