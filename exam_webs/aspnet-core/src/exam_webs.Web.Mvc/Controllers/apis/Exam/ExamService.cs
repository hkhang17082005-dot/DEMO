using System;
using Abp.UI;
using System.IO;
using System.Linq;
using Abp.Dependency;
using Xceed.Words.NET;
using Xceed.Document.NET;
using exam_webs.Questions;
using exam_webs.Controllers;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

using ExamEntity = exam_webs.Exams.Exam;
using UserExamEntity = exam_webs.UserExam.UserExam;

namespace exam_webs.Web.Controllers.apis.Exam;

public partial class ExamService(
   IRepository<ExamEntity> examRepository,
   IRepository<Question> questionRepository,
   IRepository<QuestionOption> optionRepository,
   IRepository<UserExamEntity> userExamRepository
   )
   : exam_websDomainServiceBase, ITransientDependency
{
   private readonly IRepository<ExamEntity> _examRepository = examRepository;
   private readonly IRepository<Question> _questionRepository = questionRepository;
   private readonly IRepository<QuestionOption> _optionRepository = optionRepository;
   private readonly IRepository<UserExamEntity> _userExamRepository = userExamRepository;

   public async Task<List<ExamEntity>> GetAllExams()
   {
      return await _examRepository.GetAllListAsync();
   }

   public async Task<List<ExamDTO>> GetListExamsForTeacher()
   {
      var exams = await _examRepository.GetAll()
          .Include(e => e.Questions)
          .ToListAsync();

      var allResults = await _userExamRepository.GetAll()
          .Where(ue => ue.IsFinished)
          .Select(ue => new { ue.ExamId, ue.UserId, ue.Score })
          .ToListAsync();

      var dtos = exams.Select(e =>
      {
         var dto = ObjectMapper.Map<ExamDTO>(e);

         var examResults = allResults.Where(r => r.ExamId == e.Id).ToList();

         dto.TotalParticipants = examResults.Select(r => r.UserId).Distinct().Count();

         dto.AverageScore = examResults.Count != 0
             ? Math.Round(examResults.Average(r => r.Score), 2)
             : 0;

         return dto;
      }).ToList();

      return dtos;
   }

   public async Task<ExamEntity> GetExamById(int id)
   {
      return await _examRepository
          .GetAll()
          .Include(e => e.Questions)
          .ThenInclude(q => q.Options)
          .FirstOrDefaultAsync(e => e.Id == id);
   }

   public async Task ChangeAnswer(int questionId, int selectedOptionId)
   {
      var options = await _optionRepository.GetAllListAsync(o => o.QuestionId == questionId);

      if (options.Count == 0) throw new UserFriendlyException("Không tìm thấy đáp án cho câu hỏi này!");

      foreach (var option in options)
      {
         option.IsCorrect = option.Id == selectedOptionId;
      }
   }

   public async Task ImportDocxToDb(Stream fileStream, string examName)
   {
      using var document = DocX.Load(fileStream);

      string finalName = examName;
      int duration = 0;

      foreach (var para in document.Paragraphs)
      {
         var text = para.Text.Trim();
         if (string.IsNullOrEmpty(text)) continue;

         if (text.StartsWith("[EXAM_TITLE]"))
         {
            finalName = text.Replace("[EXAM_TITLE]", "").Trim();
         }
         else if (text.StartsWith("[EXAM_TIME]"))
         {
            int.TryParse(text.Replace("[EXAM_TIME]", "").Trim(), out duration);
         }
         else if (text.StartsWith("[PART:"))
         {
            break;
         }
      }

      var examId = await _examRepository.InsertAndGetIdAsync(new ExamEntity
      {
         Name = finalName,
         DurationMinutes = duration,
         IsActive = true
      });

      List<Paragraph> currentPartParagraphs = [];
      string currentPart = "";

      foreach (var para in document.Paragraphs)
      {
         var text = para.Text.Trim();

         if (string.IsNullOrEmpty(text)) continue;

         if (text.StartsWith("[PART:") && text.EndsWith(":START]"))
         {
            currentPart = text.Split(':')[1]; // Lấy Part Number
            currentPartParagraphs.Clear();

            continue;
         }

         if (text.StartsWith("[PART:") && text.EndsWith(":END]"))
         {
            IPartParser parser = currentPart switch
            {
               "5" => new Part5Parser(_questionRepository),
               "6" => new ReadingPartParser(_questionRepository),
               "7" => new ReadingPart7Parser(_questionRepository),
               _ => null
            };

            if (parser != null) await parser.ParseAsync(currentPartParagraphs, examId);
            continue;
         }
         else if (duration == 0 && text.StartsWith("[EXAM_TIME]"))
         {
            int.TryParse(text.Replace("[EXAM_TIME]", "").Trim(), out duration);
            continue;
         }

         currentPartParagraphs.Add(para);
      }
   }

   public async Task BulkUpdateExam(BulkEditExamDto input)
   {
      var exam = await _examRepository.GetAll()
          .Include(e => e.Questions)
          .ThenInclude(q => q.Options)
          .FirstOrDefaultAsync(e => e.Id == input.ExamId) ?? throw new UserFriendlyException("Không tìm thấy bài thi!");

      exam.Name = input.Name;
      exam.Description = input.Description;

      foreach (var qDto in input.Questions)
      {
         var question = exam.Questions.FirstOrDefault(x => x.Id == qDto.Id);
         if (question == null) continue;

         question.TitleQuestion = qDto.TitleQuestion;
         question.ReadingText = qDto.ReadingText;

         foreach (var oDto in qDto.Options)
         {
            var option = question.Options.FirstOrDefault(x => x.Id == oDto.Id);
            if (option == null) continue;

            option.OptionText = oDto.OptionText;
            option.IsCorrect = oDto.IsCorrect;
         }
      }

      await _examRepository.UpdateAsync(exam);
   }

}
