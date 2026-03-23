using System;

namespace exam_webs.Web.Models.Exam
{
    public class ExamResultViewModel
    {
        public string ExamTitle { get; set; }
        public string StudentName { get; set; }
        public int CorrectAnswers { get; set; }
        public int TotalQuestions { get; set; }
        public double Score { get; set; }
        public DateTime SubmitTime { get; set; }
    }
}