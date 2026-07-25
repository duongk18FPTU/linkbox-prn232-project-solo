using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using LinkBox.BusinessObjects.DTOs.Bookmarklet;
using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.Enums;
using LinkBoxRazorPagesClient.Pages.Links;
using LinkBoxRazorPagesClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NSubstitute;

namespace LinkBox.Tests;

public class BookmarkletCreatePageTests
{
    [Fact]
    public async Task OnGetAsync_PrefillsServerValidatedCapturedUrl()
    {
        var capture = new BookmarkletCaptureDto
        {
            Url = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
            Platform = Platform.YouTube,
            PlatformName = nameof(Platform.YouTube)
        };
        var model = CreatePageModel(request =>
        {
            if (request.RequestUri?.AbsolutePath == "/api/bookmarklet/capture")
            {
                return JsonResponse(
                    ApiResponse<BookmarkletCaptureDto>.SuccessResponse(capture));
            }

            return JsonResponse(
                ApiResponse<List<CategoryResponseDto>>.SuccessResponse(
                    new List<CategoryResponseDto>()));
        });

        var result = await model.OnGetAsync(
            "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
            CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.Equal(capture.Url, model.Input.Url);
        Assert.Equal(nameof(Platform.YouTube), model.CapturedPlatformName);
        Assert.Null(model.CapturedUrlError);
    }

    [Fact]
    public async Task OnGetAsync_ShowsValidationErrorForUnsafeCapturedUrl()
    {
        var model = CreatePageModel(request =>
        {
            if (request.RequestUri?.AbsolutePath == "/api/bookmarklet/capture")
            {
                return JsonResponse(
                    ApiResponse<object>.ErrorResponse(
                        "Validation failed",
                        new List<string>
                        {
                            "URL must be an absolute http or https address."
                        }),
                    HttpStatusCode.BadRequest);
            }

            return JsonResponse(
                ApiResponse<List<CategoryResponseDto>>.SuccessResponse(
                    new List<CategoryResponseDto>()));
        });

        var result = await model.OnGetAsync(
            "javascript:alert(1)",
            CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.Equal(string.Empty, model.Input.Url);
        Assert.Contains("absolute http or https", model.CapturedUrlError);
    }

    private static CreateModel CreatePageModel(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
    {
        var handler = new StubHttpMessageHandler(responseFactory);
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient("LinkBoxApi").Returns(_ =>
            new HttpClient(handler, disposeHandler: false)
            {
                BaseAddress = new Uri("https://api.linkbox.test/")
            });

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim("jwt_token", "test-jwt")
                },
                "TestAuth"))
        };
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(httpContext);

        return new CreateModel(
            new LinkApiService(factory, accessor),
            new CategoryApiService(factory, accessor),
            new BookmarkletApiService(factory, accessor))
        {
            PageContext = new PageContext
            {
                HttpContext = httpContext
            }
        };
    }

    private static HttpResponseMessage JsonResponse<T>(
        T body,
        HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new HttpResponseMessage(statusCode)
        {
            Content = JsonContent.Create(body)
        };
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage>
            _responseFactory;

        public StubHttpMessageHandler(
            Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            _responseFactory = responseFactory;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_responseFactory(request));
        }
    }
}
