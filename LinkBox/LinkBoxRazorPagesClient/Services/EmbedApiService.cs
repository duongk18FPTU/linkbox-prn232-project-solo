using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Embed;

namespace LinkBoxRazorPagesClient.Services;

public class EmbedApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public EmbedApiService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<(LinkEmbedPreviewDto? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        GetPreviewAsync(int id, CancellationToken cancellationToken = default)
    {
        return SendAsync<LinkEmbedPreviewDto>(
            client => client.GetAsync($"api/embed/{id}", cancellationToken),
            cancellationToken);
    }

    public Task<(PagedResponse<EmbedCatalogItemDto>? Data, bool IsUnauthorized, HttpStatusCode? StatusCode, string? Error)>
        GetPublicCatalogAsync(
            int pageIndex,
            int pageSize,
            CancellationToken cancellationToken = default)
    {
        var query =
            $"PageIndex={Uri.EscapeDataString(pageIndex.ToString())}&PageSize={Uri.EscapeDataString(pageSize.ToString())}";
        return SendAsync<PagedResponse<EmbedCatalogItemDto>>(
            client => client.GetAsync($"api/embed/public?{query}", cancellationToken),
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

            var error = await ReadErrorMessageAsync(response, cancellationToken);
            return (
                default,
                response.StatusCode == HttpStatusCode.Unauthorized,
                response.StatusCode,
                error);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (default, false, HttpStatusCode.GatewayTimeout, "The API request timed out. Please try again.");
        }
        catch (HttpRequestException)
        {
            return (default, false, HttpStatusCode.BadGateway, "LinkBox API is unavailable. Please try again.");
        }
        catch (JsonException)
        {
            return (default, false, HttpStatusCode.BadGateway, "The API returned an invalid response.");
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
}
