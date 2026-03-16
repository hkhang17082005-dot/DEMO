using System.ComponentModel.DataAnnotations;

namespace exam_webs.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}