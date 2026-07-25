using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Discover;
using LinkBox.BusinessObjects.DTOs.Link;

namespace LinkBoxRazorPagesClient.Services;

public class DiscoverApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public DiscoverApiService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<(PagedResponse<DiscoverLinkDto>? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        GetLinksAsync(
            DiscoverFilterDto filter,
            CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(filter);
        return SendAsync<PagedResponse<DiscoverLinkDto>>(
            client => client.GetAsync($"api/discover?{query}", cancellationToken),
            cancellationToken);
    }

    public Task<(DiscoverLinkDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        GetLinkAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<DiscoverLinkDto>(
            client => client.GetAsync($"api/discover/{id}", cancellationToken),
            cancellationToken);
    }

    public Task<(LikeStatusDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        LikeAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<LikeStatusDto>(
            client => client.PutAsJsonAsync(
                $"api/discover/{id}/like",
                new { },
                cancellationToken),
            cancellationToken);
    }

    public Task<(LikeStatusDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        UnlikeAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<LikeStatusDto>(
            client => client.DeleteAsync($"api/discover/{id}/like", cancellationToken),
            cancellationToken);
    }

    public Task<(LinkDetailDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        CloneAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<LinkDetailDto>(
            client => client.PostAsJsonAsync(
                $"api/discover/{id}/clone",
                new { },
                cancellationToken),
            cancellationToken);
    }

    private async Task<(T? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        SendAsync<T>(
            Func<HttpClient, Task<HttpResponseMessage>> send,
            CancellationToken cancellationToken)
    {
        try
        {
            using var client = CreateAuthorizedClient();
            using var response = await send(client);
            if (response.IsSuccessStatusCode)
            {
                var api = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(
                    JsonOptions,
                    cancellationToken);
                return (api is not null ? api.Data : default, false, response.StatusCode, null);
            }

            return (
                default,
                response.StatusCode == HttpStatusCode.Unauthorized,
                response.StatusCode,
                await ReadErrorMessageAsync(response, cancellationToken));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (
                default,
                false,
                HttpStatusCode.GatewayTimeout,
                "The API request timed out. Please try again.");
        }
        catch (HttpRequestException)
        {
            return (
                default,
                false,
                HttpStatusCode.BadGateway,
                "LinkBox API is unavailable. Please try again.");
        }
        catch (JsonException)
        {
            return (
                default,
                false,
                HttpStatusCode.BadGateway,
                "The API returned an invalid response.");
        }
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = _httpClientFactory.CreateClient("LinkBoxApi");
        var token = _httpContextAccessor.HttpContext?.User.FindFirst("jwt_token")?.Value;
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

    private static string BuildQuery(DiscoverFilterDto filter)
    {
        var values = new List<KeyValuePair<string, string>>
        {
            new("PageIndex", filter.PageIndex.ToString()),
            new("PageSize", filter.PageSize.ToString()),
            new("SortBy", filter.SortBy ?? "newest")
        };

        AddIfPresent(values, "SearchKeyword", filter.SearchKeyword);
        AddIfPresent(values, "Tag", filter.Tag);

        if (filter.Platform.HasValue)
        {
            values.Add(new("Platform", filter.Platform.Value.ToString()));
        }

        return string.Join(
            "&",
            values.Select(pair =>
                $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
    }

    private static void AddIfPresent(
        ICollection<KeyValuePair<string, string>> values,
        string key,
        string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values.Add(new(key, value.Trim()));
        }
    }
}
