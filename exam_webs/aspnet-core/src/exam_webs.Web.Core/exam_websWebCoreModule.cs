using Abp.AspNetCore;
using Abp.AspNetCore.Configuration;
using Abp.AspNetCore.SignalR;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Zero.Configuration;
using exam_webs.Authentication.JwtBearer;
using exam_webs.Configuration;
using exam_webs.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

namespace exam_webs
{
   /// <summary>
   /// Module lõi phía Web của hệ thống, chịu trách nhiệm cấu hình chính cho ứng dụng Web
   /// </summary>
   [DependsOn(
        typeof(exam_websApplicationModule),
        typeof(Exam_websEntityFrameworkModule),
        typeof(AbpAspNetCoreModule)
       , typeof(AbpAspNetCoreSignalRModule)
    )]
   public class exam_websWebCoreModule : AbpModule
   {
      private readonly IWebHostEnvironment _env;
      private readonly IConfigurationRoot _appConfiguration;

      /// <summary>
      /// Khởi tạo instance mới cho <see cref="exam_websWebCoreModule"/>!
      /// </summary>
      /// <param name="env">Môi trường máy chủ web.</param>
      public exam_websWebCoreModule(IWebHostEnvironment env)
      {
         _env = env;
         _appConfiguration = env.GetAppConfiguration();
      }

      /// <summary>
      /// Thực hiện cấu hình trước khi module được khởi tạo
      /// </summary>
      public override void PreInitialize()
      {
         Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
             exam_websConsts.ConnectionStringName
         );

         // Use database for language management
         Configuration.Modules.Zero().LanguageManagement.EnableDbLocalization();

         Configuration.Modules.AbpAspNetCore()
              .CreateControllersForAppServices(
                  typeof(exam_websApplicationModule).GetAssembly()
              );

         ConfigureTokenAuth();
      }

      /// <summary>
      /// Cấu hình xác thực bằng Token JWT
      /// </summary>
      private void ConfigureTokenAuth()
      {
         IocManager.Register<TokenAuthConfiguration>();
         var tokenAuthConfig = IocManager.Resolve<TokenAuthConfiguration>();

         tokenAuthConfig.SecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_appConfiguration["Authentication:JwtBearer:SecurityKey"]));
         tokenAuthConfig.Issuer = _appConfiguration["Authentication:JwtBearer:Issuer"];
         tokenAuthConfig.Audience = _appConfiguration["Authentication:JwtBearer:Audience"];
         tokenAuthConfig.SigningCredentials = new SigningCredentials(tokenAuthConfig.SecurityKey, SecurityAlgorithms.HmacSha256);
         tokenAuthConfig.Expiration = TimeSpan.FromDays(1);
      }

      /// <summary>
      /// Khởi tạo module và đăng ký các dependency dựa trên quy ước
      /// </summary>
      public override void Initialize()
      {
         IocManager.RegisterAssemblyByConvention(typeof(exam_websWebCoreModule).GetAssembly());
      }

      /// <summary>
      /// Thực hiện các tác vụ sau khi module đã được khởi tạo
      /// </summary>
      public override void PostInitialize()
      {
         IocManager.Resolve<ApplicationPartManager>()
             .AddApplicationPartsIfNotAddedBefore(typeof(exam_websWebCoreModule).Assembly);
      }
   }
}
