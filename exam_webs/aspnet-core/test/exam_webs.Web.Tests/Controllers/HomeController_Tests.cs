using exam_webs.Models.TokenAuth;
using exam_webs.Web.Controllers;
using Shouldly;
using System.Threading.Tasks;
using Xunit;

namespace exam_webs.Web.Tests.Controllers;

public class HomeController_Tests : exam_websWebTestBase
{
    [Fact]
    public async Task Index_Test()
    {
        await AuthenticateAsync(null, new AuthenticateModel
        {
            UserNameOrEmailAddress = "admin",
            Password = "123qwe"
        });

        //Act
        var response = await GetResponseAsStringAsync(
            GetUrl<HomeController>(nameof(HomeController.Index))
        );

        //Assert
        response.ShouldNotBeNullOrEmpty();
    }
}