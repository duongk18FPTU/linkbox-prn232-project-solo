using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LinkBox.BusinessObjects.DTOs.Category;
using LinkBox.BusinessObjects.DTOs.Common;
using LinkBox.BusinessObjects.DTOs.Tag;

namespace LinkBoxRazorPagesClient.Services;

public class CategoryApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CategoryApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    // ── Helpers ────────────────────────────────────────────────

    private HttpClient CreateAuthorizedClient()
    {
        var client = _httpClientFactory.CreateClient("LinkBoxApi");
        var token = _httpContextAccessor.HttpContext?.User
            .FindFirst("jwt_token")?.Value;
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private async Task<T?> ReadResponse<T>(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        var api = JsonSerializer.Deserialize<ApiResponse<T>>(body, JsonOptions);
        return api != null ? api.Data : default;
    }

    private async Task<string?> ReadErrorMessage(HttpResponseMessage response)
    {
        try
        {
            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body))
                return $"API error HTTP {(int)response.StatusCode}";

            var el = JsonSerializer.Deserialize<JsonElement>(body, JsonOptions);
            if (el.ValueKind == JsonValueKind.Object)
            {
                if (el.TryGetProperty("message", out var m) && !string.IsNullOrEmpty(m.GetString()))
                    return m.GetString();
                if (el.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Array && errs.GetArrayLength() > 0)
                    return string.Join(", ", errs.EnumerateArray().Select(e => e.GetString()));
            }
            return $"API error HTTP {(int)response.StatusCode}";
        }
        catch
        {
            return $"API error HTTP {(int)response.StatusCode}";
        }
    }

    // ── Category CRUD ──────────────────────────────────────────

    public async Task<(List<CategoryResponseDto>? Data, bool IsUnauthorized, string? Error)> GetCategoriesAsync()
    {
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync("api/category");
        if (response.IsSuccessStatusCode)
            return (await ReadResponse<List<CategoryResponseDto>>(response), false, null);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return (null, true, "Session expired");
        return (null, false, await ReadErrorMessage(response));
    }

    public async Task<(CategoryResponseDto? Data, bool IsUnauthorized, string? Error)> GetCategoryAsync(int id)
    {
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"api/category/{id}");
        if (response.IsSuccessStatusCode)
            return (await ReadResponse<CategoryResponseDto>(response), false, null);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return (null, true, "Session expired");
        return (null, false, await ReadErrorMessage(response));
    }

    public async Task<(CategoryResponseDto? Data, bool IsUnauthorized, string? Error)> CreateCategoryAsync(CreateCategoryDto dto)
    {
        var client = CreateAuthorizedClient();
        var response = await client.PostAsJsonAsync("api/category", dto);
        if (response.IsSuccessStatusCode)
            return (await ReadResponse<CategoryResponseDto>(response), false, null);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return (null, true, "Session expired");
        return (null, false, await ReadErrorMessage(response));
    }

    public async Task<(CategoryResponseDto? Data, bool IsUnauthorized, string? Error)> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
    {
        var client = CreateAuthorizedClient();
        var response = await client.PutAsJsonAsync($"api/category/{id}", dto);
        if (response.IsSuccessStatusCode)
            return (await ReadResponse<CategoryResponseDto>(response), false, null);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return (null, true, "Session expired");
        return (null, false, await ReadErrorMessage(response));
    }

    public async Task<(bool Success, bool IsUnauthorized, string? Error)> DeleteCategoryAsync(int id)
    {
        var client = CreateAuthorizedClient();
        var response = await client.DeleteAsync($"api/category/{id}");
        if (response.IsSuccessStatusCode)
            return (true, false, null);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return (false, true, "Session expired");
        return (false, false, await ReadErrorMessage(response));
    }

    // ── Tag search ─────────────────────────────────────────────

    public async Task<List<TagDto>> SearchTagsAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return new();
        var client = CreateAuthorizedClient();
        var response = await client.GetAsync($"api/tag/search?q={Uri.EscapeDataString(query)}");
        if (!response.IsSuccessStatusCode) return new();
        return await ReadResponse<List<TagDto>>(response) ?? new();
    }
}
