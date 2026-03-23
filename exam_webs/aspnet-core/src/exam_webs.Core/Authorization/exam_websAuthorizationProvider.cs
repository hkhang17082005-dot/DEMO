using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;

namespace exam_webs.Authorization;

public class Exam_websAuthorizationProvider : AuthorizationProvider
{
   public override void SetPermissions(IPermissionDefinitionContext context)
   {
      context.CreatePermission(PermissionNames.Pages_Users, L("Users"));
      context.CreatePermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));
      context.CreatePermission(PermissionNames.Pages_Roles, L("Roles"));
      context.CreatePermission(PermissionNames.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
      //* Todo: Gán quyền của User
      var exams = context.GetPermissionOrNull(PermissionNames.Pages_Exams)
            ?? context.CreatePermission(PermissionNames.Pages_Exams, L("Exams"));

      exams.CreateChildPermission(PermissionNames.Pages_Exams_Manage, L("ManageExams"));
      exams.CreateChildPermission(PermissionNames.Pages_Exams_Take, L("TakeExams"));
   }

   private static ILocalizableString L(string name)
   {
      return new LocalizableString(name, exam_websConsts.LocalizationSourceName);
   }
}
