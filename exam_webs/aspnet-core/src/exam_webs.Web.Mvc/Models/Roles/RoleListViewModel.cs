using exam_webs.Roles.Dto;
using System.Collections.Generic;

namespace exam_webs.Web.Models.Roles;

public class RoleListViewModel
{
    public IReadOnlyList<PermissionDto> Permissions { get; set; }
}
