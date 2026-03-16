using exam_webs.Configuration;
using exam_webs.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace exam_webs.EntityFrameworkCore;

/* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
public class exam_websDbContextFactory : IDesignTimeDbContextFactory<exam_websDbContext>
{
    public exam_websDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<exam_websDbContext>();

        /*
         You can provide an environmentName parameter to the AppConfigurations.Get method. 
         In this case, AppConfigurations will try to read appsettings.{environmentName}.json.
         Use Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") method or from string[] args to get environment if necessary.
         https://docs.microsoft.com/en-us/ef/core/cli/dbcontext-creation?tabs=dotnet-core-cli#args
         */
        var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

        exam_websDbContextConfigurer.Configure(builder, configuration.GetConnectionString(exam_websConsts.ConnectionStringName));

        return new exam_websDbContext(builder.Options);
    }
}
