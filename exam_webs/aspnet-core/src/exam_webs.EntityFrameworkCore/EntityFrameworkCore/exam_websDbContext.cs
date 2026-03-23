using Abp.Zero.EntityFrameworkCore;
using exam_webs.Authorization.Roles;
using exam_webs.Authorization.Users;
using exam_webs.Exams;
using exam_webs.MultiTenancy;
using exam_webs.Questions;
using Microsoft.EntityFrameworkCore;

using UserExamEntity = exam_webs.UserExam.UserExam;
using UserAnswerEntity = exam_webs.UserExam.UserAnswer;

namespace exam_webs.EntityFrameworkCore;

public class Exam_websDbContext(DbContextOptions<Exam_websDbContext> options)
   : AbpZeroDbContext<Tenant, Role, User, Exam_websDbContext>(options)
{
   /* Các bảng dành cho đề thi */
   public virtual DbSet<Exam> Exams { get; set; }
   public virtual DbSet<Question> Questions { get; set; }
   public virtual DbSet<QuestionOption> QuestionOptions { get; set; }

   /* Các bảng dành cho kết quả thi */
   public virtual DbSet<UserExamEntity> UserExams { get; set; }
   public virtual DbSet<UserAnswerEntity> UserAnswers { get; set; }

   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<UserAnswerEntity>(b =>
      {
         b.HasOne(ua => ua.UserExam)
         .WithMany(ue => ue.UserAnswers)
         .HasForeignKey(ua => ua.UserExamId)
         .OnDelete(DeleteBehavior.NoAction);
      });
   }
}
