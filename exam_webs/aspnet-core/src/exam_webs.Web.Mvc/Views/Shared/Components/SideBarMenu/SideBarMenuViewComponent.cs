using Abp.Application.Navigation;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace exam_webs.Web.Views.Shared.Components.SideBarMenu;

public class SideBarMenuViewComponent(
    IUserNavigationManager userNavigationManager,
    IAbpSession abpSession) : exam_websViewComponent
{
   private readonly IUserNavigationManager _userNavigationManager = userNavigationManager;
   private readonly IAbpSession _abpSession = abpSession;

   public async Task<IViewComponentResult> InvokeAsync()
   {
      var model = new SideBarMenuViewModel
      {
         MainMenu = await _userNavigationManager.GetMenuAsync("MainMenu", _abpSession.ToUserIdentifier())
      };

      return View(model);
   }
}
