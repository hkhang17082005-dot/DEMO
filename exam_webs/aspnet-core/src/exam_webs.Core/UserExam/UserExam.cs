using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using exam_webs.Authorization.Users;
using exam_webs.Exams;
using exam_webs.Questions;

namespace exam_webs.UserExam;

public class UserExam : FullAuditedEntity
{
   public long UserId { get; set; }
   public int ExamId { get; set; }

   [ForeignKey("ExamId")]
   public virtual Exam Exam { get; set; }

   public DateTime StartTime { get; set; }
   public DateTime? EndTime { get; set; }

   public double Score { get; set; }
   public int TotalCorrectAnswers { get; set; }
   public bool IsFinished { get; set; }

   public virtual ICollection<UserAnswer> UserAnswers { get; set; }
}

public class UserAnswer : FullAuditedEntity
{
   public int UserExamId { get; set; }
   [ForeignKey(nameof(UserExamId))]
   public virtual UserExam UserExam { get; set; }

   public int QuestionId { get; set; }
   public int? SelectedOptionId { get; set; }

   public string TextAnswer { get; set; }
   public bool IsCorrect { get; set; }
}
