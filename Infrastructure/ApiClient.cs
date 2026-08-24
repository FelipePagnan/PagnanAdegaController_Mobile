// ═══════════════════════════════════════════════════════════
// ERP Adega — API Client (MAUI)
// Conecta ao mesmo backend .NET 8 da versão Web/Desktop
// ═══════════════════════════════════════════════════════════

using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ERP.Adega.Mobile.Infrastructure;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly TokenStorage _tokenStorage;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public ApiClient(HttpClient http, TokenStorage tokenStorage)
    {
        _http = http;
        _tokenStorage = tokenStorage;
    }

    private void SetAuthHeader()
    {
        if (!string.IsNullOrEmpty(_tokenStorage.Token))
        {
            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenStorage.Token);
        }
    }

    // ── Verificar conectividade ──────────────────────────────
    private static void EnsureConnectivity()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            throw new ApiException("Sem conexão com a internet. Operações de alteração exigem conexão (RN-016).", 0);
    }

    // ── GET ──────────────────────────────────────────────────
    public async Task<T?> GetAsync<T>(string url, CancellationToken ct = default)
    {
        SetAuthHeader();
        var response = await _http.GetAsync(url, ct);
        await EnsureSuccess(response);
        var json = await response.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    // ── GET com query params ─────────────────────────────────
    public async Task<T?> GetAsync<T>(string url, Dictionary<string, string?> queryParams, CancellationToken ct = default)
    {
        var query = string.Join("&", queryParams
            .Where(p => p.Value != null)
            .Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!)}"));

        var fullUrl = string.IsNullOrEmpty(query) ? url : $"{url}?{query}";
        return await GetAsync<T>(fullUrl, ct);
    }

    // ── POST ─────────────────────────────────────────────────
    public async Task<T?> PostAsync<T>(string url, object body, CancellationToken ct = default)
    {
        EnsureConnectivity(); // RN-016: alterações exigem conexão
        SetAuthHeader();
        var json = JsonSerializer.Serialize(body, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(url, content, ct);
        await EnsureSuccess(response);
        var responseJson = await response.Content.ReadAsStringAsync(ct);
        if (string.IsNullOrWhiteSpace(responseJson)) return default;
        return JsonSerializer.Deserialize<T>(responseJson, JsonOptions);
    }

    // ── POST sem retorno ─────────────────────────────────────
    public async Task PostAsync(string url, object body, CancellationToken ct = default)
    {
        EnsureConnectivity(); // RN-016
        SetAuthHeader();
        var json = JsonSerializer.Serialize(body, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(url, content, ct);
        await EnsureSuccess(response);
    }

    // ── PUT ──────────────────────────────────────────────────
    public async Task PutAsync(string url, object body, CancellationToken ct = default)
    {
        EnsureConnectivity(); // RN-016
        SetAuthHeader();
        var json = JsonSerializer.Serialize(body, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PutAsync(url, content, ct);
        await EnsureSuccess(response);
    }

    // ── PUT com retorno ──────────────────────────────────────
    public async Task<T?> PutAsync<T>(string url, object body, CancellationToken ct = default)
    {
        EnsureConnectivity(); // RN-016
        SetAuthHeader();
        var json = JsonSerializer.Serialize(body, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PutAsync(url, content, ct);
        await EnsureSuccess(response);
        var responseJson = await response.Content.ReadAsStringAsync(ct);
        if (string.IsNullOrWhiteSpace(responseJson)) return default;
        return JsonSerializer.Deserialize<T>(responseJson, JsonOptions);
    }

    // ── DELETE ───────────────────────────────────────────────
    public async Task DeleteAsync(string url, CancellationToken ct = default)
    {
        EnsureConnectivity(); // RN-016
        SetAuthHeader();
        var response = await _http.DeleteAsync(url, ct);
        await EnsureSuccess(response);
    }

    // ── Verificar resposta ───────────────────────────────────
    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            string mensagem;

            try
            {
                var err = JsonSerializer.Deserialize<Dictionary<string, string>>(body, JsonOptions);
                mensagem = err?.GetValueOrDefault("erro")
                    ?? err?.GetValueOrDefault("mensagem")
                    ?? err?.GetValueOrDefault("title")
                    ?? $"Erro {(int)response.StatusCode}";
            }
            catch
            {
                mensagem = $"Erro {(int)response.StatusCode}: {response.ReasonPhrase}";
            }

            throw new ApiException(mensagem, (int)response.StatusCode);
        }
    }
}

public class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}
