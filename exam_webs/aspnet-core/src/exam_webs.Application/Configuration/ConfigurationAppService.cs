using Abp.Authorization;
using Abp.Runtime.Session;
using exam_webs.Configuration.Dto;
using System.Threading.Tasks;

namespace exam_webs.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : exam_websAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}
