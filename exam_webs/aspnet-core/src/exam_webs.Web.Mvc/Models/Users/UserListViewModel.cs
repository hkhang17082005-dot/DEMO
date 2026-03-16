using exam_webs.Roles.Dto;
using System.Collections.Generic;

namespace exam_webs.Web.Models.Users;

public class UserListViewModel
{
    public IReadOnlyList<RoleDto> Roles { get; set; }
}
