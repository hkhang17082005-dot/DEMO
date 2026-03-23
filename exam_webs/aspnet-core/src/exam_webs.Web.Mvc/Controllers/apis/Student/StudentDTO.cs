using System;

namespace exam_webs.Web.Controllers.apis.Student;

public class StudentExamListDTO
{
   public int Id { get; set; }
   public string Name { get; set; }
   public string Description { get; set; }
   public int DurationMinutes { get; set; }
   public bool IsActive { get; set; }

   public bool HasTaken { get; set; }
   public double? LastScore { get; set; }
   public int? CorrectAnswers { get; set; }
   public int TotalQuestions { get; set; }
}

public class StudentExamAttemptDTO
{
   public int Id { get; set; }
   public string ExamName { get; set; }
   public DateTime CreationTime { get; set; }
   public double Score { get; set; }
   public int TotalCorrectAnswers { get; set; }
   public int TotalQuestions { get; set; }
}
