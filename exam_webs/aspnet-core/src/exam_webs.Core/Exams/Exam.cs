using System;
using System.Collections.Generic;
using Abp.Domain.Entities.Auditing;
using exam_webs.Questions;

namespace exam_webs.Exams;

public class Exam : FullAuditedEntity
{
   public required string Name { get; set; }
   public string Description { get; set; }
   public int DurationMinutes { get; set; }
   public DateTime? StartTime { get; set; }
   public DateTime? EndTime { get; set; }
   public bool IsActive { get; set; }
   public virtual ICollection<Question> Questions { get; set; }
}
