using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using exam_webs.Exams;

namespace exam_webs.Questions;

public class Question : FullAuditedEntity
{
   public string TitleQuestion { get; set; }
   public string ReadingText { get; set; }
   public bool Shuffle { get; set; }
   public TypeQuestion QuestionType { get; set; }

   public int ExamId { get; set; }

   [ForeignKey(nameof(ExamId))]
   public virtual Exam Exam { get; set; }

   public int? ParentQuestionId { get; set; }
   [ForeignKey(nameof(ParentQuestionId))]
   public virtual Question ParentQuestion { get; set; }
   public virtual ICollection<Question> SubQuestions { get; set; }

   public virtual ICollection<QuestionOption> Options { get; set; }
}

public class QuestionOption : FullAuditedEntity
{
   public required string OptionText { get; set; }
   public bool IsCorrect { get; set; }
   public int QuestionId { get; set; }
   [ForeignKey(nameof(QuestionId))]
   public virtual Question Question { get; set; }
}

public enum TypeQuestion
{
   Single,
   Multiple
}
