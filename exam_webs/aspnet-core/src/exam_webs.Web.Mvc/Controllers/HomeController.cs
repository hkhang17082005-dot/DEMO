using Abp.AspNetCore.Mvc.Authorization;
using exam_webs.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace exam_webs.Web.Controllers;

[AbpMvcAuthorize]
public class HomeController : exam_websControllerBase
{
    public ActionResult Index()
    {
        return View();
    }
}
