using System;
using System.Linq;
using Xceed.Document.NET;
using exam_webs.Questions;
using exam_webs.Controllers;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace exam_webs.Web.Controllers.apis.Exam;

public interface IPartParser
{
   Task ParseAsync(List<Paragraph> paragraphs, int examId);
}

public partial class Part5Parser(IRepository<Question, int> questionRepository)
    : IPartParser
{
   public async Task ParseAsync(List<Paragraph> paragraphs, int examId)
   {
      Question lastQuestion = null;
      foreach (var p in paragraphs)
      {
         var text = p.Text.Trim();
         if (string.IsNullOrEmpty(text)) continue;

         if (QuestionRegex().IsMatch(text))
         {
            bool isShuffle = text.Contains("[SHUFFLE:TRUE]", StringComparison.OrdinalIgnoreCase);

            string cleanTitle = text;

            cleanTitle = QuestionRegex().Replace(cleanTitle, "").Trim();
            cleanTitle = cleanTitle.Replace("[SHUFFLE:TRUE]", "", StringComparison.OrdinalIgnoreCase).Trim();
            cleanTitle = MyRegex().Replace(cleanTitle, " ");

            lastQuestion = await questionRepository.InsertAsync(new Question
            {
               ExamId = examId,
               TitleQuestion = cleanTitle,
               QuestionType = TypeQuestion.Single,
               Shuffle = isShuffle,
               Options = [] // Sửa tại đây
            });
         }
         else if (OptionRegex().IsMatch(text) && lastQuestion != null)
         {
            lastQuestion.Options.Add(new QuestionOption
            {
               OptionText = text,
               IsCorrect = false,
               QuestionId = lastQuestion.Id
            });
         }
         else if (text.Contains("[KEY:") && lastQuestion != null)
         {
            var correctLetter = text.Replace("[KEY:", "").Replace("]", "").Trim();
            var option = lastQuestion.Options.FirstOrDefault(o => o.OptionText.StartsWith($"[{correctLetter}]"));
            if (option != null) option.IsCorrect = true;
         }
      }
   }

   [GeneratedRegex(@"\[Q:\d+\]")]
   private static partial Regex QuestionRegex();
   [GeneratedRegex(@"^\[[A-D]\]")]
   private static partial Regex OptionRegex();
   [GeneratedRegex(@"\s+")]
   private static partial Regex MyRegex();
}

public partial class ReadingPartParser(IRepository<Question, int> questionRepository)
    : IPartParser
{
   public async Task ParseAsync(List<Paragraph> paragraphs, int examId)
   {
      string readingText = "";
      bool isInsidePassage = false;

      var questionMap = new Dictionary<string, Question>();
      Question lastQuestionInPart = null;

      foreach (var p in paragraphs)
      {
         var text = p.Text.Trim();
         if (string.IsNullOrEmpty(text)) continue;

         if (text == "[PASSAGE_START]") { isInsidePassage = true; readingText = ""; continue; }
         if (text == "[PASSAGE_END]") { isInsidePassage = false; continue; }

         if (isInsidePassage)
         {
            readingText += p.Text + "\n";

            var matches = QuestionRegex().Matches(text);
            foreach (Match match in matches)
            {
               var qCode = match.Value; // [QW:131]
               var qNumber = MyRegex().Match(qCode).Value;

               if (!questionMap.ContainsKey(qNumber))
               {
                  var newQ = new Question
                  {
                     ExamId = examId,
                     TitleQuestion = qCode,
                     ReadingText = "",
                     Options = []
                  };
                  questionMap[qNumber] = newQ;
               }
            }
            continue;
         }

         var qMatch = QuestionRegex().Match(text);
         if (qMatch.Success)
         {
            var qCode = qMatch.Value;
            var qNumber = MyRegex().Match(qCode).Value;

            if (!questionMap.TryGetValue(qNumber, out lastQuestionInPart))
            {
               lastQuestionInPart = new Question
               {
                  ExamId = examId,
                  TitleQuestion = text,
                  ReadingText = readingText,
                  Options = []
               };
               questionMap[qNumber] = lastQuestionInPart;
            }
            else
            {
               lastQuestionInPart.TitleQuestion = text;
               lastQuestionInPart.ReadingText = readingText;
            }
         }
         else if (OptionRegex().IsMatch(text) && lastQuestionInPart != null)
         {
            if (!lastQuestionInPart.Options.Any(o => o.OptionText == text))
            {
               lastQuestionInPart.Options.Add(new QuestionOption
               {
                  OptionText = text,
                  IsCorrect = false
               });
            }
         }
         else if (text.Contains("[KEY:") && lastQuestionInPart != null)
         {
            var correctLetter = text.Replace("[KEY:", "").Replace("]", "").Trim();
            var option = lastQuestionInPart.Options.FirstOrDefault(o => o.OptionText.StartsWith($"[{correctLetter}]"));
            if (option != null) option.IsCorrect = true;
         }
      }

      foreach (var q in questionMap.Values)
      {
         await questionRepository.InsertAsync(q);
      }
   }

   [GeneratedRegex(@"\[QW?:\d+\]")]
   private static partial Regex QuestionRegex();
   [GeneratedRegex(@"^\[[A-D]\]")]
   private static partial Regex OptionRegex();
   [GeneratedRegex(@"\d+")]
   private static partial Regex MyRegex();
}

public partial class ReadingPart7Parser(IRepository<Question, int> questionRepository)
    : IPartParser
{
   public async Task ParseAsync(List<Paragraph> paragraphs, int examId)
   {
      string currentPassage = "";
      bool isInsidePassage = false;

      List<Question> questionsInCurrentGroup = [];
      Question lastQuestion = null;

      foreach (var p in paragraphs)
      {
         var text = p.Text.Trim();
         if (string.IsNullOrEmpty(text)) continue;

         if (text == "[PASSAGE_START]") { isInsidePassage = true; currentPassage = ""; continue; }
         if (text == "[PASSAGE_END]") { isInsidePassage = false; continue; }

         if (isInsidePassage)
         {
            currentPassage += p.Text + "\n";
            continue;
         }

         var qMatch = QuestionRegex().Match(text);
         if (qMatch.Success)
         {
            bool isShuffle = text.Contains("[SHUFFLE:TRUE]", StringComparison.OrdinalIgnoreCase);

            // Làm sạch tiêu đề: bỏ [Q:147], bỏ [SHUFFLE...], bỏ khoảng trắng thừa
            string cleanTitle = QuestionRegex().Replace(text, "").Trim();
            cleanTitle = cleanTitle.Replace("[SHUFFLE:TRUE]", "", StringComparison.OrdinalIgnoreCase).Trim();
            cleanTitle = SpaceRegex().Replace(cleanTitle, " ");

            lastQuestion = new Question
            {
               ExamId = examId,
               TitleQuestion = cleanTitle,
               ReadingText = currentPassage,
               QuestionType = TypeQuestion.Single,
               Shuffle = isShuffle,
               Options = []
            };
            questionsInCurrentGroup.Add(lastQuestion);
         }
         else if (OptionRegex().IsMatch(text) && lastQuestion != null)
         {
            lastQuestion.Options.Add(new QuestionOption
            {
               OptionText = text,
               IsCorrect = false
            });
         }

         else if (text.Contains("[KEY:") && lastQuestion != null)
         {
            var correctLetter = text.Replace("[KEY:", "").Replace("]", "").Trim();
            var option = lastQuestion.Options.FirstOrDefault(o => o.OptionText.StartsWith($"[{correctLetter}]"));
            if (option != null) option.IsCorrect = true;
         }
      }

      // Lưu tất cả câu hỏi của nhóm này vào DB
      foreach (var q in questionsInCurrentGroup)
      {
         await questionRepository.InsertAsync(q);
      }
   }

   [GeneratedRegex(@"\[Q:\d+\]")]
   private static partial Regex QuestionRegex();
   [GeneratedRegex(@"^\[[A-D]\]")]
   private static partial Regex OptionRegex();
   [GeneratedRegex(@"\s+")]
   private static partial Regex SpaceRegex();
}
