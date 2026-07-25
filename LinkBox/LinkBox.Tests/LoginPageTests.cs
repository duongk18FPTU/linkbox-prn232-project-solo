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

        model.ReturnUrl = "/MyLinks";

        var result = model.OnGet();

        Assert.IsType<PageResult>(result);
        Assert.Equal(sessionError, model.ErrorMessage);
        Assert.Equal("/MyLinks", model.ReturnUrl);
        Assert.False(model.TempData.ContainsKey("ErrorMessage"));
    }

    [Theory]
    [InlineData("https://malicious.example/steal")]
    [InlineData("//malicious.example/steal")]
    [InlineData("/\\malicious.example/steal")]
    public void OnGet_RejectsExternalReturnUrl(string returnUrl)
    {
        var httpContext = new DefaultHttpContext();
        var model = new LoginModel(
            new AuthApiService(Substitute.For<IHttpClientFactory>()))
        {
            ReturnUrl = returnUrl,
            PageContext = new PageContext
            {
                HttpContext = httpContext
            },
            TempData = new TempDataDictionary(
                httpContext,
                Substitute.For<ITempDataProvider>())
        };

        var result = model.OnGet();

        Assert.IsType<PageResult>(result);
        Assert.Null(model.ReturnUrl);
    }
}
