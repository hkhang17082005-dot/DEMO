using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using exam_webs.Configuration;
using exam_webs.Web.Controllers.apis.Exam;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace exam_webs.Web.Startup;

[DependsOn(typeof(exam_websWebCoreModule))]
public class Exam_websWebMvcModule(IWebHostEnvironment env) : AbpModule
{
   private readonly IWebHostEnvironment _env = env;
   private readonly IConfigurationRoot _appConfiguration = env.GetAppConfiguration();

   public override void PreInitialize()
   {
      Configuration.Navigation.Providers.Add<Exam_websNavigationProvider>();

      Configuration.Modules.AbpAutoMapper().Configurators.Add(config =>
      {
         config.CreateMap<Exams.Exam, ExamDTO>();
      });
   }

   public override void Initialize()
   {
      IocManager.RegisterAssemblyByConvention(typeof(Exam_websWebMvcModule).GetAssembly());
   }
}
