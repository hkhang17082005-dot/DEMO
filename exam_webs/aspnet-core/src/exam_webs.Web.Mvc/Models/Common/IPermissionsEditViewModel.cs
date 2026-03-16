using exam_webs.Roles.Dto;
using System.Collections.Generic;

namespace exam_webs.Web.Models.Common;

public interface IPermissionsEditViewModel
{
    List<FlatPermissionDto> Permissions { get; set; }
}