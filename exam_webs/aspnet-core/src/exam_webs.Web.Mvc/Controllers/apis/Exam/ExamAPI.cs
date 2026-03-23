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

   // ========== CHỨC NĂNG 2: TẠO ĐỀ THI TỪ NGÂN HÀNG CÂU HỎI ==========
   [HttpPost("CreateFromBank")]
   [Consumes("multipart/form-data")]
   public async Task<IActionResult> CreateFromBank(
      [FromForm] IFormFile file,
      [FromForm] string examName,
      [FromForm] int durationMinutes = 75,
      [FromForm] int part5Count = 10,
      [FromForm] int part6GroupCount = 2,
      [FromForm] int part6SingleCount = 3,
      [FromForm] int part7GroupCount = 5,
      [FromForm] int part7SingleCount = 10)
   {
      try
      {
         if (file == null || file.Length == 0)
            return BadRequest(new { success = false, error = "Vui lòng chọn file .docx hợp lệ" });

         if (string.IsNullOrEmpty(examName))
            return BadRequest(new { success = false, error = "Tên đề thi không được để trống" });

         using var stream = file.OpenReadStream();

         var newExamId = await _examService.CreateExamFromBank(
            stream,
            examName,
            durationMinutes,
            part5Count,
            part6GroupCount,
            part6SingleCount,
            part7GroupCount,
            part7SingleCount
         );

         return Ok(new { success = true, examId = newExamId });
      }
      catch (UserFriendlyException ex)
      {
         return BadRequest(new { success = false, error = ex.Message });
      }
      catch (Exception ex)
      {
         return StatusCode(500, new { success = false, error = "Có lỗi xảy ra: " + ex.Message });
      }
   }
}
