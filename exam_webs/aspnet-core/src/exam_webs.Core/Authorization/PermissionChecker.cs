using Abp.Authorization;
using exam_webs.Authorization.Roles;
using exam_webs.Authorization.Users;

namespace exam_webs.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
