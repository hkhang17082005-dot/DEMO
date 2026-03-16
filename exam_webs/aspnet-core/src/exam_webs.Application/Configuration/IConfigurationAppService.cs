using exam_webs.Configuration.Dto;
using System.Threading.Tasks;

namespace exam_webs.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
