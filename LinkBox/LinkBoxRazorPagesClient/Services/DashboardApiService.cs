using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Dashboard;

namespace LinkBoxRazorPagesClient.Services;

public class DashboardApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public DashboardApiService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<(DashboardStatsDto? Data, bool IsUnauthorized, string? Error)>
        GetUserStatsAsync(CancellationToken cancellationToken = default)
    {
        return SendAsync<DashboardStatsDto>(
            "api/dashboard",
            includeAccessToken: true,
            cancellationToken);
    }

    public Task<(PublicDashboardStatsDto? Data, bool IsUnauthorized, string? Error)>
        GetPublicStatsAsync(CancellationToken cancellationToken = default)
    {
        return SendAsync<PublicDashboardStatsDto>(
            "api/dashboard/public",
            includeAccessToken: false,
            cancellationToken);
    }

    private async Task<(T? Data, bool IsUnauthorized, string? Error)> SendAsync<T>(
        string requestUri,
        bool includeAccessToken,
        CancellationToken cancellationToken)
    {
        try
        {
            using var client = _httpClientFactory.CreateClient("LinkBoxApi");
            if (includeAccessToken)
            {
                var token = _httpContextAccessor.HttpContext?
                    .User.FindFirst("jwt_token")?.Value;
                if (!string.IsNullOrWhiteSpace(token))
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }
            }

            using var response = await client.GetAsync(requestUri, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var api = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(
                    JsonOptions,
                    cancellationToken);

                return api is not null
                    ? (api.Data, false, null)
                    : (default, false, "The API returned an empty response.");
            }

            return (
                default,
                response.StatusCode == HttpStatusCode.Unauthorized,
                await ReadErrorMessageAsync(response, cancellationToken));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (default, false, "The dashboard request timed out. Please try again.");
        }
        catch (HttpRequestException)
        {
            return (default, false, "LinkBox API is unavailable. Please try again.");
        }
        catch (JsonException)
        {
            return (default, false, "The API returned an invalid dashboard response.");
        }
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
