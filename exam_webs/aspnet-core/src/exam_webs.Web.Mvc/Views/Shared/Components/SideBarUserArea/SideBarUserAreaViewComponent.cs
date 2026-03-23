using Abp.Configuration.Startup;
using exam_webs.Sessions;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace exam_webs.Web.Views.Shared.Components.SideBarUserArea;

public class SideBarUserAreaViewComponent(
   ISessionAppService sessionAppService,
   IMultiTenancyConfig multiTenancyConfig) : exam_websViewComponent
{
   private readonly ISessionAppService _sessionAppService = sessionAppService;
   private readonly IMultiTenancyConfig _multiTenancyConfig = multiTenancyConfig;

   public async Task<IViewComponentResult> InvokeAsync()
   {
      var model = new SideBarUserAreaViewModel
      {
         LoginInformations = await _sessionAppService.GetCurrentLoginInformations(),
         IsMultiTenancyEnabled = _multiTenancyConfig.IsEnabled,
      };

      return View(model);
   }
}
