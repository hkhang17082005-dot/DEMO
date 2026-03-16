using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace exam_webs.Controllers
{
    public abstract class exam_websControllerBase : AbpController
    {
        protected exam_websControllerBase()
        {
            LocalizationSourceName = exam_websConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
