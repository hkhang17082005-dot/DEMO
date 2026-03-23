using Abp.Domain.Services;

namespace exam_webs.Controllers
{
   public abstract class exam_websDomainServiceBase : DomainService
   {
      protected exam_websDomainServiceBase()
      {
         LocalizationSourceName = "exam_webs";
      }
   }
}
