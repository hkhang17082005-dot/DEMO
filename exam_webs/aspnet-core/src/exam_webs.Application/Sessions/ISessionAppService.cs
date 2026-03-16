using Abp.Application.Services;
using exam_webs.Sessions.Dto;
using System.Threading.Tasks;

namespace exam_webs.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
