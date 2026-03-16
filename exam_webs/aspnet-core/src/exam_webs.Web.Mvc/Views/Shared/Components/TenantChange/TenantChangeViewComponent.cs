using Abp.ObjectMapping;
using exam_webs.Sessions;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace exam_webs.Web.Views.Shared.Components.TenantChange;

public class TenantChangeViewComponent : exam_websViewComponent
{
    private readonly ISessionAppService _sessionAppService;
    private readonly IObjectMapper _objectMapper;

    public TenantChangeViewComponent(ISessionAppService sessionAppService, IObjectMapper objectMapper)
    {
        _sessionAppService = sessionAppService;
        _objectMapper = objectMapper;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var loginInfo = await _sessionAppService.GetCurrentLoginInformations();
        var model = _objectMapper.Map<TenantChangeViewModel>(loginInfo);
        return View(model);
    }
}
