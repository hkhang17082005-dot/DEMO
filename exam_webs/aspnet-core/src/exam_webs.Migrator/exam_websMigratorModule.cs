using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using exam_webs.Configuration;
using exam_webs.EntityFrameworkCore;
using exam_webs.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace exam_webs.Migrator;

[DependsOn(typeof(exam_websEntityFrameworkModule))]
public class exam_websMigratorModule : AbpModule
{
   private readonly IConfigurationRoot _appConfiguration;

   public exam_websMigratorModule(exam_websEntityFrameworkModule abpProjectNameEntityFrameworkModule)
   {
      abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

      _appConfiguration = AppConfigurations.Get(
          typeof(exam_websMigratorModule).GetAssembly().GetDirectoryPathOrNull()
      );
   }

   public override void PreInitialize()
   {
      Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
          exam_websConsts.ConnectionStringName
      );

      Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
      Configuration.ReplaceService(
          typeof(IEventBus),
          () => IocManager.IocContainer.Register(
              Component.For<IEventBus>().Instance(NullEventBus.Instance)
          )
      );
   }

   public override void Initialize()
   {
      IocManager.RegisterAssemblyByConvention(typeof(exam_websMigratorModule).GetAssembly());
      ServiceCollectionRegistrar.Register(IocManager);
   }
}
