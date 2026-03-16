using System.ComponentModel.DataAnnotations;

namespace exam_webs.Configuration.Dto;

public class ChangeUiThemeInput
{
    [Required]
    [StringLength(32)]
    public string Theme { get; set; }
}
