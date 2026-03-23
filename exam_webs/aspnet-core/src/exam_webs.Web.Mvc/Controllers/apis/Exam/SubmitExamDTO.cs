using System;
using System.Collections.Generic;

namespace exam_webs.Web.Controllers.apis.Exam;

public class SubmitExamDTO
{
   public int ExamId { get; set; }
   public List<UserSelectionDTO> Answers { get; set; }
}

public class UserSelectionDTO
{
   public int QuestionId { get; set; }
   public int? SelectedOptionId { get; set; }
}

public class ExamResultViewModel
{
   public int UserExamId { get; set; }
   public string ExamName { get; set; }
   public double Score { get; set; }
   public int TotalCorrect { get; set; }
   public int TotalQuestions { get; set; }
   public DateTime EndTime { get; set; }
   public List<QuestionResultDTO> Questions { get; set; }
}

public class QuestionResultDTO
{
   public int QuestionId { get; set; }
   public string Title { get; set; }
   public string ReadingText { get; set; }
   public int? SelectedOptionId { get; set; }
   public List<OptionResultDTO> Options { get; set; }
}

public class OptionResultDTO
{
   public int Id { get; set; }
   public string Text { get; set; }
   public bool IsCorrect { get; set; }
}
