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
            currentPart = text.Split(':')[1];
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

   // ========== CHỨC NĂNG 2: TẠO ĐỀ THI TỪ NGÂN HÀNG CÂU HỎI ==========
   // Giải pháp: Parse toàn bộ câu hỏi từ file Word vào một "exam tạm",
   // sau đó random chọn đúng số lượng theo cấu hình từng Part,
   // rồi tạo đề thi mới với các câu hỏi đã chọn.
   public async Task<int> CreateExamFromBank(
      Stream fileStream,
      string examName,
      int durationMinutes,
      int part5Count,
      int part6GroupCount,
      int part6SingleCount,
      int part7GroupCount,
      int part7SingleCount)
   {
      // Bước 1: Tạo exam tạm để parse toàn bộ câu hỏi từ file
      var tempExamId = await _examRepository.InsertAndGetIdAsync(new ExamEntity
      {
         Name = "__BANK_TEMP__",
         DurationMinutes = 0,
         IsActive = false
      });

      // Bước 2: Parse file Word vào exam tạm
      using var document = DocX.Load(fileStream);
      List<Paragraph> currentPartParagraphs = [];
      string currentPart = "";

      foreach (var para in document.Paragraphs)
      {
         var text = para.Text.Trim();
         if (string.IsNullOrEmpty(text)) continue;

         if (text.StartsWith("[PART:") && text.EndsWith(":START]"))
         {
            currentPart = text.Split(':')[1];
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

            if (parser != null) await parser.ParseAsync(currentPartParagraphs, tempExamId);
            continue;
         }

         currentPartParagraphs.Add(para);
      }

      // Bước 3: Lấy toàn bộ câu hỏi từ exam tạm
      var allQuestions = await _questionRepository.GetAll()
          .Include(q => q.Options)
          .Where(q => q.ExamId == tempExamId)
          .ToListAsync();

      var rng = new Random();

      // Phân loại câu hỏi theo Part
      // Part 5: không có ReadingText
      var part5Questions = allQuestions
          .Where(q => string.IsNullOrEmpty(q.ReadingText))
          .OrderBy(_ => rng.Next())
          .Take(part5Count)
          .ToList();

      // Part 6 & 7: có ReadingText
      var questionsWithReading = allQuestions
          .Where(q => !string.IsNullOrEmpty(q.ReadingText))
          .ToList();

      // Nhóm theo ReadingText
      var groups = questionsWithReading
          .GroupBy(q => q.ReadingText)
          .ToList();

      // Part 6: nhóm nhỏ hơn (thường 2-3 câu/đoạn)
      var part6Groups = groups.Where(g => g.Count() <= 4).ToList();
      // Part 7: nhóm lớn hơn (thường 4-5 câu/đoạn)
      var part7Groups = groups.Where(g => g.Count() > 4).ToList();

      // Chọn câu nhóm từ Part 6
      var selectedPart6 = part6Groups
          .OrderBy(_ => rng.Next())
          .Take(part6GroupCount)
          .SelectMany(g => g)
          .ToList();

      // Chọn câu đơn từ Part 6 (không thuộc nhóm đã chọn)
      var part6SinglePool = questionsWithReading
          .Where(q => !selectedPart6.Contains(q))
          .OrderBy(_ => rng.Next())
          .Take(part6SingleCount)
          .ToList();

      // Chọn câu nhóm từ Part 7
      var selectedPart7 = part7Groups
          .OrderBy(_ => rng.Next())
          .Take(part7GroupCount)
          .SelectMany(g => g)
          .ToList();

      // Chọn câu đơn từ Part 7
      var part7SinglePool = questionsWithReading
          .Where(q => !selectedPart7.Contains(q) && !selectedPart6.Contains(q) && !part6SinglePool.Contains(q))
          .OrderBy(_ => rng.Next())
          .Take(part7SingleCount)
          .ToList();

      // Bước 4: Tạo exam mới với các câu đã chọn
      var newExamId = await _examRepository.InsertAndGetIdAsync(new ExamEntity
      {
         Name = examName,
         DurationMinutes = durationMinutes,
         IsActive = true
      });

      // Gán câu hỏi vào exam mới
      var selectedQuestions = part5Questions
          .Concat(selectedPart6)
          .Concat(part6SinglePool)
          .Concat(selectedPart7)
          .Concat(part7SinglePool)
          .ToList();

      foreach (var q in selectedQuestions)
      {
         await _questionRepository.InsertAsync(new Question
         {
            ExamId = newExamId,
            TitleQuestion = q.TitleQuestion,
            ReadingText = q.ReadingText,
            QuestionType = q.QuestionType,
            Shuffle = q.Shuffle,
            Options = q.Options.Select(o => new QuestionOption
            {
               OptionText = o.OptionText,
               IsCorrect = o.IsCorrect
            }).ToList()
         });
      }

      // Bước 5: Xóa exam tạm
      var tempQuestions = await _questionRepository.GetAllListAsync(q => q.ExamId == tempExamId);
      foreach (var q in tempQuestions)
         await _questionRepository.DeleteAsync(q);

      var tempExam = await _examRepository.GetAsync(tempExamId);
      await _examRepository.DeleteAsync(tempExam);

      return newExamId;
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
