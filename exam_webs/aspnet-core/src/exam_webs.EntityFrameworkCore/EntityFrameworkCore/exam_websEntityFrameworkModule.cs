using Abp.EntityFrameworkCore.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Zero.EntityFrameworkCore;
using exam_webs.EntityFrameworkCore.Seed;

namespace exam_webs.EntityFrameworkCore;

[DependsOn(
    typeof(exam_websCoreModule),
    typeof(AbpZeroCoreEntityFrameworkCoreModule))]
public class Exam_websEntityFrameworkModule : AbpModule
{
   /* Used it tests to skip dbcontext registration, in order to use in-memory database of EF Core */
   public bool SkipDbContextRegistration { get; set; }

   public bool SkipDbSeed { get; set; }

   public override void PreInitialize()
   {
      if (!SkipDbContextRegistration)
      {
         Configuration.Modules.AbpEfCore().AddDbContext<Exam_websDbContext>(options =>
         {
            if (options.ExistingConnection != null)
            {
               Exam_websDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
            }
            else
            {
               Exam_websDbContextConfigurer.Configure(options.DbContextOptions, options.ConnectionString);
            }
         });
      }
   }

   public override void Initialize()
   {
      IocManager.RegisterAssemblyByConvention(typeof(Exam_websEntityFrameworkModule).GetAssembly());
   }

   public override void PostInitialize()
   {
      if (!SkipDbSeed)
      {
         SeedHelper.SeedHostDb(IocManager);
      }
   }
}
