using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using exam_webs.Controllers;
using exam_webs.Web.Controllers.apis.Student;
using Microsoft.AspNetCore.Mvc;

namespace exam_webs.Web.Controllers.Routes;

[AbpMvcAuthorize]
public class StudentController(StudentService studentService) : Exam_websControllerBase
{
   private readonly StudentService _studentService = studentService;

   [HttpGet("Student/ExamList")]
   public async Task<IActionResult> ExamList()
   {
      var model = await _studentService.GetExamsForStudent();
      return View(model);
   }

   [HttpGet("Student/TakeExam/{id}")]
   public async Task<IActionResult> TakeExam(int id)
   {
      var exam = await _studentService.GetExamForDoing(id);
      if (exam == null) return NotFound();

      return View(exam);
   }

   [HttpGet("Student/Attempts/{examId}")]
   public async Task<IActionResult> Attempts(int examId)
   {
      var attempts = await _studentService.GetExamAttempts(examId);

      return View(attempts);
   }

   [HttpGet("Student/Result/{id}")]
   public async Task<IActionResult> Result(int id)
   {
      var result = await _studentService.GetExamResultDetail(id);

      return View(result);
   }
}
