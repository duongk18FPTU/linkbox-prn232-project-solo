using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Link;

namespace LinkBoxRazorPagesClient.Services;

public class LinkApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public LinkApiService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<(PagedResponse<LinkListItemDto>? Data, bool IsUnauthorized, string? Error)> GetLinksAsync(
        LinkFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(filter);
        return SendAsync<PagedResponse<LinkListItemDto>>(
            client => client.GetAsync($"api/link?{query}", cancellationToken),
            cancellationToken);
    }

    public Task<(LinkDetailDto? Data, bool IsUnauthorized, string? Error)> GetLinkAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<LinkDetailDto>(
            client => client.GetAsync($"api/link/{id}", cancellationToken),
            cancellationToken);
    }

    public Task<(LinkDetailDto? Data, bool IsUnauthorized, string? Error)> CreateLinkAsync(
        LinkCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<LinkDetailDto>(
            client => client.PostAsJsonAsync("api/link", dto, cancellationToken),
            cancellationToken);
    }

    public Task<(LinkDetailDto? Data, bool IsUnauthorized, string? Error)> UpdateLinkAsync(
        int id,
        LinkUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<LinkDetailDto>(
            client => client.PutAsJsonAsync($"api/link/{id}", dto, cancellationToken),
            cancellationToken);
    }

    public Task<(LinkDetailDto? Data, bool IsUnauthorized, string? Error)> UpdateVisibilityAsync(
        int id,
        LinkVisibilityUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<LinkDetailDto>(
            client => client.PatchAsJsonAsync(
                $"api/link/{id}/visibility",
                dto,
                cancellationToken),
            cancellationToken);
    }

    public async Task<(bool Success, bool IsUnauthorized, string? Error)> DeleteLinkAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = CreateAuthorizedClient();
            using var response = await client.DeleteAsync($"api/link/{id}", cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                return (true, false, null);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, true, "Your session has expired.");
            }

            return (false, false, await ReadErrorMessageAsync(response, cancellationToken));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (false, false, "The API request timed out. Please try again.");
        }
        catch (HttpRequestException)
        {
            return (false, false, "LinkBox API is unavailable. Please try again.");
        }
    }

    private async Task<(T? Data, bool IsUnauthorized, string? Error)> SendAsync<T>(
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
                return (api is not null ? api.Data : default, false, null);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (default, true, "Your session has expired.");
            }

            return (default, false, await ReadErrorMessageAsync(response, cancellationToken));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (default, false, "The API request timed out. Please try again.");
        }
        catch (HttpRequestException)
        {
            return (default, false, "LinkBox API is unavailable. Please try again.");
        }
        catch (JsonException)
        {
            return (default, false, "The API returned an invalid response.");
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

    private static string BuildQuery(LinkFilterDto filter)
    {
        var values = new List<KeyValuePair<string, string>>
        {
            new("PageIndex", filter.PageIndex.ToString()),
            new("PageSize", filter.PageSize.ToString()),
            new("SortBy", filter.SortBy ?? "createdAt"),
            new("IsDescending", filter.IsDescending.ToString())
        };

        AddIfPresent(values, "SearchKeyword", filter.SearchKeyword);
        AddIfPresent(values, "Tag", filter.Tag);

        if (filter.CategoryId.HasValue)
        {
            values.Add(new("CategoryId", filter.CategoryId.Value.ToString()));
        }

        if (filter.Platform.HasValue)
        {
            values.Add(new("Platform", filter.Platform.Value.ToString()));
        }

        if (filter.Visibility.HasValue)
        {
            values.Add(new("Visibility", filter.Visibility.Value.ToString()));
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
