using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.SharedBox;

namespace LinkBoxRazorPagesClient.Services;

public class SharedBoxApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public SharedBoxApiService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<(PagedResponse<SharedBoxSummaryDto>? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        GetSharedBoxesAsync(
            SharedBoxFilterDto filter,
            CancellationToken cancellationToken = default)
    {
        var query = BuildQuery(filter);
        return SendAsync<PagedResponse<SharedBoxSummaryDto>>(
            client => client.GetAsync($"api/sharedbox?{query}", cancellationToken),
            cancellationToken);
    }

    public Task<(SharedBoxDetailDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        GetSharedBoxAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<SharedBoxDetailDto>(
            client => client.GetAsync($"api/sharedbox/{id}", cancellationToken),
            cancellationToken);
    }

    public Task<(SharedBoxDetailDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        CreateSharedBoxAsync(
            SharedBoxCreateDto dto,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<SharedBoxDetailDto>(
            client => client.PostAsJsonAsync("api/sharedbox", dto, cancellationToken),
            cancellationToken);
    }

    public Task<(SharedBoxDetailDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        UpdateSharedBoxAsync(
            int id,
            SharedBoxUpdateDto dto,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<SharedBoxDetailDto>(
            client => client.PutAsJsonAsync(
                $"api/sharedbox/{id}",
                dto,
                cancellationToken),
            cancellationToken);
    }

    public Task<(SharedBoxMemberDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        InviteMemberAsync(
            int id,
            SharedBoxInviteDto dto,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<SharedBoxMemberDto>(
            client => client.PostAsJsonAsync(
                $"api/sharedbox/{id}/members",
                dto,
                cancellationToken),
            cancellationToken);
    }

    public Task<(SharedBoxLinkDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        AddLinkAsync(
            int id,
            SharedBoxAddLinkDto dto,
            CancellationToken cancellationToken = default)
    {
        return SendAsync<SharedBoxLinkDto>(
            client => client.PostAsJsonAsync(
                $"api/sharedbox/{id}/links",
                dto,
                cancellationToken),
            cancellationToken);
    }

    public Task<(bool Success, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        DeleteSharedBoxAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        return SendCommandAsync(
            client => client.DeleteAsync($"api/sharedbox/{id}", cancellationToken),
            cancellationToken);
    }

    public Task<(bool Success, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        RemoveMemberAsync(
            int id,
            int memberUserId,
            CancellationToken cancellationToken = default)
    {
        return SendCommandAsync(
            client => client.DeleteAsync(
                $"api/sharedbox/{id}/members/{memberUserId}",
                cancellationToken),
            cancellationToken);
    }

    public Task<(bool Success, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        LeaveSharedBoxAsync(
            int id,
            CancellationToken cancellationToken = default)
    {
        return SendCommandAsync(
            client => client.PostAsync(
                $"api/sharedbox/{id}/leave",
                content: null,
                cancellationToken),
            cancellationToken);
    }

    public Task<(bool Success, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        RemoveLinkAsync(
            int id,
            int linkId,
            CancellationToken cancellationToken = default)
    {
        return SendCommandAsync(
            client => client.DeleteAsync(
                $"api/sharedbox/{id}/links/{linkId}",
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

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (default, true, response.StatusCode, "Your session has expired.");
            }

            return (
                default,
                false,
                response.StatusCode,
                await ReadErrorMessageAsync(response, cancellationToken));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (default, false, null, "The API request timed out. Please try again.");
        }
        catch (HttpRequestException)
        {
            return (default, false, null, "LinkBox API is unavailable. Please try again.");
        }
        catch (JsonException)
        {
            return (default, false, null, "The API returned an invalid response.");
        }
    }

    private async Task<(bool Success, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        SendCommandAsync(
            Func<HttpClient, Task<HttpResponseMessage>> send,
            CancellationToken cancellationToken)
    {
        var result = await SendAsync<object>(send, cancellationToken);
        return (
            result.StatusCode is >= HttpStatusCode.OK and < HttpStatusCode.MultipleChoices,
            result.IsUnauthorized,
            result.StatusCode,
            result.Error);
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

    private static string BuildQuery(SharedBoxFilterDto filter)
    {
        var values = new List<KeyValuePair<string, string>>
        {
            new("PageIndex", filter.PageIndex.ToString()),
            new("PageSize", filter.PageSize.ToString()),
            new("SortBy", filter.SortBy ?? "updatedAt"),
            new("IsDescending", filter.IsDescending.ToString()),
            new("Scope", filter.Scope)
        };

        if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
        {
            values.Add(new("SearchKeyword", filter.SearchKeyword.Trim()));
        }

        return string.Join(
            "&",
            values.Select(pair =>
                $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value)}"));
    }
}
