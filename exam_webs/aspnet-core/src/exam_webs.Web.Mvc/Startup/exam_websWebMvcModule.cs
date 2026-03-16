using Abp.Modules;
using Abp.Reflection.Extensions;
using exam_webs.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace exam_webs.Web.Startup;

[DependsOn(typeof(exam_websWebCoreModule))]
public class exam_websWebMvcModule : AbpModule
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfigurationRoot _appConfiguration;

    public exam_websWebMvcModule(IWebHostEnvironment env)
    {
        _env = env;
        _appConfiguration = env.GetAppConfiguration();
    }

    public override void PreInitialize()
    {
        Configuration.Navigation.Providers.Add<exam_websNavigationProvider>();
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(exam_websWebMvcModule).GetAssembly());
    }
}
