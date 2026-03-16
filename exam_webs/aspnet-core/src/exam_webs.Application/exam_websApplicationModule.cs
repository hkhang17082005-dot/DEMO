using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using exam_webs.Authorization;

namespace exam_webs;

[DependsOn(
    typeof(exam_websCoreModule),
    typeof(AbpAutoMapperModule))]
public class exam_websApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<exam_websAuthorizationProvider>();
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(exam_websApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
