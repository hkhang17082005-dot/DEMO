using Abp.Application.Services;
using exam_webs.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace exam_webs.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}
