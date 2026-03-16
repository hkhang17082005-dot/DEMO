using exam_webs.Roles.Dto;
using exam_webs.Users.Dto;
using System.Collections.Generic;
using System.Linq;

namespace exam_webs.Web.Models.Users;

public class EditUserModalViewModel
{
    public UserDto User { get; set; }

    public IReadOnlyList<RoleDto> Roles { get; set; }

    public bool UserIsInRole(RoleDto role)
    {
        return User.RoleNames != null && User.RoleNames.Any(r => r == role.NormalizedName);
    }
}
