using Abp.AspNetCore.Mvc.ViewComponents;

namespace exam_webs.Web.Views;

public abstract class exam_websViewComponent : AbpViewComponent
{
    protected exam_websViewComponent()
    {
        LocalizationSourceName = exam_websConsts.LocalizationSourceName;
    }
}
