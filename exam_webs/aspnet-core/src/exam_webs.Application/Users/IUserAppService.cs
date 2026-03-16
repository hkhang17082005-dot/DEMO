using Abp.Application.Services;
using Abp.Application.Services.Dto;
using exam_webs.Roles.Dto;
using exam_webs.Users.Dto;
using System.Threading.Tasks;

namespace exam_webs.Users;

public interface IUserAppService : IAsyncCrudAppService<UserDto, long, PagedUserResultRequestDto, CreateUserDto, UserDto>
{
    Task DeActivate(EntityDto<long> user);
    Task Activate(EntityDto<long> user);
    Task<ListResultDto<RoleDto>> GetRoles();
    Task ChangeLanguage(ChangeUserLanguageDto input);

    Task<bool> ChangePassword(ChangePasswordDto input);
}
