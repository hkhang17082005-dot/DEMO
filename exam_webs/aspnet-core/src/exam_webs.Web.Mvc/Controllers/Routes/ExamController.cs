using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using exam_webs.Authorization;
using exam_webs.Controllers;
using exam_webs.Web.Controllers.apis.Exam;
using Microsoft.AspNetCore.Mvc;

namespace exam_webs.Web.Controllers.Routes;

public class ExamController(ExamService examService) : Exam_websControllerBase
{
   private readonly ExamService _examService = examService;

   [AbpMvcAuthorize(PermissionNames.Pages_Exams)]
   public async Task<IActionResult> Index()
   {
      var listExamsDTO = await _examService.GetListExamsForTeacher();
      return View(listExamsDTO);
   }

   [AbpMvcAuthorize(PermissionNames.Pages_Exams)]
   public async Task<IActionResult> Create()
   {
      return View();
   }

   // ========== CHỨC NĂNG 2: TẠO ĐỀ TỪ NGÂN HÀNG CÂU HỎI ==========
   [AbpMvcAuthorize(PermissionNames.Pages_Exams)]
   public IActionResult CreateFromBank()
   {
      return View();
   }

   [HttpGet("details/{id}")]
   public async Task<IActionResult> GetDetails(int id)
   {
      var exam = await _examService.GetExamById(id);

      if (exam == null)
         return NotFound($"Không tìm thấy bài thi với ID: {id}");

      var examDTO = ObjectMapper.Map<ExamDTO>(exam);

      return View(examDTO);
   }

   [AbpMvcAuthorize(PermissionNames.Pages_Exams)]
   [HttpGet("/Edit/{id}")]
   public async Task<IActionResult> Edit(int id)
   {
      var exam = await _examService.GetExamById(id);

      if (exam == null)
         return NotFound($"Không tìm thấy bài thi với ID: {id}");

      var examDto = ObjectMapper.Map<ExamDTO>(exam);

      return View(examDto);
   }
}
