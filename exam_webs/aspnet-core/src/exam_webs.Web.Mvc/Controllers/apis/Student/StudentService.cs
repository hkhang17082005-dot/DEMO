using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using exam_webs.Controllers;
using exam_webs.UserExam;
using exam_webs.Web.Controllers.apis.Exam;
using Microsoft.EntityFrameworkCore;

using ExamEntity = exam_webs.Exams.Exam;
using UserExamEntity = exam_webs.UserExam.UserExam;

namespace exam_webs.Web.Controllers.apis.Student;

public class StudentService(
    IRepository<ExamEntity, int> examRepository,
    IRepository<UserExamEntity, int> userExamRepository,
    IAbpSession abpSession)
    : exam_websDomainServiceBase, ITransientDependency
{
   private readonly IRepository<ExamEntity, int> _examRepository = examRepository;
   private readonly IRepository<UserExamEntity, int> _userExamRepository = userExamRepository;
   private readonly IAbpSession _abpSession = abpSession;

   public async Task<ExamResultViewModel> GetExamResultDetail(int userExamId)
   {
      var userExam = await _userExamRepository.GetAll()
         .Include(ue => ue.UserAnswers)
         .Include(ue => ue.Exam).ThenInclude(e => e.Questions).ThenInclude(q => q.Options)
         .FirstOrDefaultAsync(ue => ue.Id == userExamId);

      if (userExam == null) return null;

      return new ExamResultViewModel
      {
         UserExamId = userExam.Id,
         ExamName = userExam.Exam.Name,
         Score = userExam.Score,
         TotalCorrect = userExam.TotalCorrectAnswers,
         TotalQuestions = userExam.Exam.Questions.Count,
         EndTime = userExam.EndTime ?? DateTime.Now,
         Questions = userExam.Exam.Questions.Select(q => new QuestionResultDTO
         {
            QuestionId = q.Id,
            Title = q.TitleQuestion,
            ReadingText = q.ReadingText,
            SelectedOptionId = userExam.UserAnswers.FirstOrDefault(ua => ua.QuestionId == q.Id)?.SelectedOptionId,
            Options = q.Options.Select(o => new OptionResultDTO
            {
               Id = o.Id,
               Text = o.OptionText,
               IsCorrect = o.IsCorrect
            }).ToList()
         }).ToList()
      };
   }

   public async Task<List<StudentExamListDTO>> GetExamsForStudent()
   {
      var currentUserId = _abpSession.GetUserId();

      var exams = await _examRepository.GetAll()
          .Where(e => e.IsActive)
          .Include(e => e.Questions)
          .ToListAsync();

      var userResults = await _userExamRepository.GetAll()
          .Where(ur => ur.UserId == currentUserId && ur.IsFinished)
          .ToListAsync();

      var resultList = exams.Select(e =>
      {
         var lastResult = userResults
               .Where(ur => ur.ExamId == e.Id)
               .OrderByDescending(ur => ur.CreationTime)
               .FirstOrDefault();

         return new StudentExamListDTO
         {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            DurationMinutes = e.DurationMinutes,
            IsActive = e.IsActive,
            TotalQuestions = e.Questions?.Count ?? 0,

            // Thông tin kết quả cũ
            HasTaken = lastResult != null,
            LastScore = lastResult?.Score,
            CorrectAnswers = lastResult?.TotalCorrectAnswers
         };
      }).ToList();

      return resultList;
   }

   public async Task<ExamDTO> GetExamForDoing(int examId)
   {
      var exam = await _examRepository.GetAll()
          .Include(e => e.Questions)
          .ThenInclude(q => q.Options)
          .FirstOrDefaultAsync(e => e.Id == examId);

      if (exam == null) return null;

      var dto = ObjectMapper.Map<ExamDTO>(exam);

      // Logic trộn đáp án cho những câu có Shuffle = true
      foreach (var q in dto.Questions)
      {
         if (q.Shuffle && q.Options != null)
         {
            q.Options = [.. q.Options.OrderBy(x => Guid.NewGuid())];
         }
      }

      return dto;
   }

   public async Task<int> SubmitResult(SubmitExamDTO input)
   {
      var currentUserId = _abpSession.GetUserId();

      // Lấy đề thi kèm đáp án đúng
      var exam = await _examRepository.GetAll()
          .Include(e => e.Questions).ThenInclude(q => q.Options)
          .FirstOrDefaultAsync(e => e.Id == input.ExamId);

      var userExam = new UserExamEntity
      {
         UserId = currentUserId,
         ExamId = input.ExamId,
         StartTime = DateTime.Now.AddMinutes(-exam.DurationMinutes), // Giả định
         EndTime = DateTime.Now,
         IsFinished = true,
         UserAnswers = []
      };

      int correctCount = 0;
      foreach (var ans in input.Answers)
      {
         var question = exam.Questions.FirstOrDefault(q => q.Id == ans.QuestionId);
         bool isCorrect = false;

         if (ans.SelectedOptionId.HasValue)
         {
            var selectedOpt = question.Options.FirstOrDefault(o => o.Id == ans.SelectedOptionId);
            isCorrect = selectedOpt != null && selectedOpt.IsCorrect;
         }

         if (isCorrect) correctCount++;

         userExam.UserAnswers.Add(new UserAnswer
         {
            QuestionId = ans.QuestionId,
            SelectedOptionId = ans.SelectedOptionId,
            IsCorrect = isCorrect
         });
      }

      userExam.TotalCorrectAnswers = correctCount;
      userExam.Score = Math.Round((double)correctCount / exam.Questions.Count * 10, 2);

      var id = await _userExamRepository.InsertAndGetIdAsync(userExam);

      return id;
   }

   public async Task<List<StudentExamAttemptDTO>> GetExamAttempts(int examId)
   {
      var currentUserId = _abpSession.GetUserId();

      var attempts = await _userExamRepository.GetAll()
          .Where(ue => ue.ExamId == examId && ue.UserId == currentUserId && ue.IsFinished)
          .OrderByDescending(ue => ue.CreationTime)
          .Select(ue => new StudentExamAttemptDTO
          {
             Id = ue.Id,
             ExamName = ue.Exam.Name,
             CreationTime = ue.CreationTime,
             Score = ue.Score,
             TotalCorrectAnswers = ue.TotalCorrectAnswers,
             TotalQuestions = ue.Exam.Questions.Count
          })
          .ToListAsync();

      return attempts;
   }

}
