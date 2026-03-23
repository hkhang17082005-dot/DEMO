using System;
using System.Threading.Tasks;
using Abp.UI;
using exam_webs.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_webs.Web.Controllers.apis.Exam;

[Route("api/[controller]")]
[ApiController]
public class ExamAPI(ExamService examService) : Exam_websControllerBase
{
   private readonly ExamService _examService = examService;

   [HttpPost("upload")]
   [Consumes("multipart/form-data")]
   public async Task<IActionResult> UploadExam([FromForm] IFormFile file, [FromForm] string examName)
   {
      if (file == null || file.Length == 0)
         return BadRequest("Vui lòng chọn file .docx hợp lệ");

      if (string.IsNullOrEmpty(examName))
         return BadRequest("Tên đề thi không được để trống");

      using (var stream = file.OpenReadStream())
      {
         await _examService.ImportDocxToDb(stream, examName);
      }

      return Ok(new { message = "Convert và lưu Database thành công!" });
   }

   [HttpPost]
   public async Task<IActionResult> SaveBulk([FromBody] BulkEditExamDto input)
   {
      try
      {
         await _examService.BulkUpdateExam(input);
         return Ok(new { success = true });
      }
      catch (UserFriendlyException ex)
      {
         return NotFound(new { message = ex.Message });
      }
      catch (Exception)
      {
         return StatusCode(500, "Có lỗi xảy ra trong quá trình lưu dữ liệu.");
      }
   }
}
