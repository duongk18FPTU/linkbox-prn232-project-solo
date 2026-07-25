using LinkBoxRazorPagesClient.Pages.Auth;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;

namespace LinkBox.Tests;

public class LoginPageTests
{
    [Fact]
    public void OnGet_ConsumesPendingSessionErrorOnTheLoginPage()
    {
        var httpContext = new DefaultHttpContext();
        var tempData = new TempDataDictionary(
            httpContext,
            Substitute.For<ITempDataProvider>());
        const string sessionError =
            "Your session has expired. Please sign in again.";
        tempData["ErrorMessage"] = sessionError;

        var model = new LoginModel(
            new AuthApiService(Substitute.For<IHttpClientFactory>()))
        {
            PageContext = new PageContext
            {
                HttpContext = httpContext
            },
            TempData = tempData
        };

        var result = model.OnGet("/MyLinks");

        Assert.IsType<PageResult>(result);
        Assert.Equal(sessionError, model.ErrorMessage);
        Assert.Equal("/MyLinks", model.ReturnUrl);
        Assert.False(model.TempData.ContainsKey("ErrorMessage"));
    }
}
