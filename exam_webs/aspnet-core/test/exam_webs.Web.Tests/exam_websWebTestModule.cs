using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using exam_webs.EntityFrameworkCore;
using exam_webs.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace exam_webs.Web.Tests;

[DependsOn(
    typeof(exam_websWebMvcModule),
    typeof(AbpAspNetCoreTestBaseModule)
)]
public class exam_websWebTestModule : AbpModule
{
    public exam_websWebTestModule(exam_websEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
    }

    public override void PreInitialize()
    {
        Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(exam_websWebTestModule).GetAssembly());
    }

    public override void PostInitialize()
    {
        IocManager.Resolve<ApplicationPartManager>()
            .AddApplicationPartsIfNotAddedBefore(typeof(exam_websWebMvcModule).Assembly);
    }
}