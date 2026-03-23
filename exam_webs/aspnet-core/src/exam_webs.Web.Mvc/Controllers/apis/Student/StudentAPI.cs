using System.Threading.Tasks;
using exam_webs.Controllers;
using exam_webs.Web.Controllers.apis.Exam;
using Microsoft.AspNetCore.Mvc;

namespace exam_webs.Web.Controllers.apis.Student;

[Route("api/[controller]")]
[ApiController]
public class StudentAPI(StudentService studentService) : Exam_websControllerBase
{
   private readonly StudentService _studentService = studentService;

   [HttpPost("Student/SubmitResult")]
   public async Task<IActionResult> SubmitResult([FromBody] SubmitExamDTO input)
   {
      var userExamId = await _studentService.SubmitResult(input);
      return Ok(new { userExamId });
   }
}
