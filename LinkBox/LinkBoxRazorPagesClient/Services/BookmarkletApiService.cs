using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Bookmarklet;
using LinkBox.BusinessObjects.DTOs.Common;

namespace LinkBoxRazorPagesClient.Services;

public class BookmarkletApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public BookmarkletApiService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<(BookmarkletCaptureDto? Data, bool IsUnauthorized, string? Error)>
        PrepareCaptureAsync(
            string url,
            CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = CreateAuthorizedClient();
            using var response = await client.PostAsJsonAsync(
                "api/bookmarklet/capture",
                new BookmarkletCaptureRequestDto { Url = url },
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var api = await response.Content.ReadFromJsonAsync<
                    ApiResponse<BookmarkletCaptureDto>>(
                    JsonOptions,
                    cancellationToken);

                return (api?.Data, false, api?.Data is null
                    ? "The API returned an invalid response."
                    : null);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (null, true, "Your session has expired.");
            }

            return (null, false, await ReadErrorMessageAsync(
                response,
                cancellationToken));
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return (null, false, "The API request timed out. Please try again.");
        }
        catch (HttpRequestException)
        {
            return (null, false, "LinkBox API is unavailable. Please try again.");
        }
        catch (JsonException)
        {
            return (null, false, "The API returned an invalid response.");
        }
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = _httpClientFactory.CreateClient("LinkBoxApi");
        var token = _httpContextAccessor.HttpContext?
            .User.FindFirst("jwt_token")?
            .Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            var api = await response.Content.ReadFromJsonAsync<ApiResponse<object>>(
                JsonOptions,
                cancellationToken);

            if (api?.Errors is { Count: > 0 })
            {
                return string.Join(" ", api.Errors);
            }

            if (!string.IsNullOrWhiteSpace(api?.Message))
            {
                return api.Message;
            }
        }
        catch (JsonException)
        {
        }

        return $"API error HTTP {(int)response.StatusCode}.";
    }
}
