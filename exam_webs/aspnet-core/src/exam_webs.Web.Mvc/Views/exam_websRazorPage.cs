using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace exam_webs.Web.Views;

public abstract class exam_websRazorPage<TModel> : AbpRazorPage<TModel>
{
    [RazorInject]
    public IAbpSession AbpSession { get; set; }

    protected exam_websRazorPage()
    {
        LocalizationSourceName = exam_websConsts.LocalizationSourceName;
    }
}
