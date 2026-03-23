using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;

using exam_webs.Questions;
using ExamEntity = exam_webs.Exams.Exam;

namespace exam_webs.Web.Controllers.apis.Exam;

[AutoMapFrom(typeof(Question))]
public class QuestionDTO : EntityDto<int>
{
   public string TitleQuestion { get; set; }
   public string ReadingText { get; set; }
   public bool Shuffle { get; set; }
   public List<QuestionOptionDTO> Options { get; set; }
}

[AutoMapFrom(typeof(QuestionOption))]
public class QuestionOptionDTO : EntityDto<int>
{
   public string OptionText { get; set; }
   public bool IsCorrect { get; set; }
}
[AutoMapFrom(typeof(ExamEntity))]
public class ExamDTO : EntityDto<int>
{
   public string Name { get; set; }
   public string Description { get; set; }
   public int DurationMinutes { get; set; }
   public bool IsActive { get; set; }
   public List<QuestionDTO> Questions { get; set; }
   public int TotalParticipants { get; set; } // Tổng số thí sinh đã thi
   public double AverageScore { get; set; }   // Điểm trung bình
}

public class BulkEditExamDto
{
   public int ExamId { get; set; }
   public string Name { get; set; }
   public string Description { get; set; }
   public List<QuestionEditDto> Questions { get; set; }
}

public class QuestionEditDto
{
   public int Id { get; set; }
   public string TitleQuestion { get; set; }
   public string ReadingText { get; set; }
   public List<OptionEditDto> Options { get; set; }
}

public class OptionEditDto
{
   public int Id { get; set; }
   public string OptionText { get; set; }
   public bool IsCorrect { get; set; }
}
