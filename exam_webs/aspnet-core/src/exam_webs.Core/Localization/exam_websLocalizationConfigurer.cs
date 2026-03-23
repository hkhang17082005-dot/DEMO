using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace exam_webs.Localization;

public static class Exam_websLocalizationConfigurer
{
   public static void Configure(ILocalizationConfiguration localizationConfiguration)
   {
      localizationConfiguration.Sources.Add(
          new DictionaryBasedLocalizationSource(exam_websConsts.LocalizationSourceName,
              new XmlEmbeddedFileLocalizationDictionaryProvider(
                  typeof(Exam_websLocalizationConfigurer).GetAssembly(),
                  "exam_webs.Localization.SourceFiles"
              )
          )
      );
   }
}
