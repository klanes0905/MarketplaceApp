using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MarketplaceApp.Services;

public sealed class FirebaseDatabaseService
{
    private readonly HttpClient _http = new();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private string BuildUrl(string path, string idToken)
    {
        var baseUrl = FirebaseConfig.DatabaseUrl.TrimEnd('/');
        if (baseUrl.Contains("YOUR_DATABASE_NAME", StringComparison.Ordinal))
            throw new InvalidOperationException("Add your Firebase Realtime Database URL in Services/FirebaseConfig.cs.");

        return $"{baseUrl}/{path.TrimStart('/')}.json?auth={Uri.EscapeDataString(idToken)}";
    }

    public async Task PutAsync<T>(string path, T value, string idToken)
    {
        using var response = await _http.PutAsJsonAsync(BuildUrl(path, idToken), value, JsonOptions);
        await EnsureSuccessAsync(response);
    }
    public async Task DeleteAsync(string path, string idToken)
    {
        using var response = await _http.DeleteAsync(
            BuildUrl(path, idToken));

        await EnsureSuccessAsync(response);
    }

    public async Task<T?> GetAsync<T>(string path, string idToken)
    {
        using var response = await _http.GetAsync(BuildUrl(path, idToken));
        await EnsureSuccessAsync(response);
        var json = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(json) || json == "null") return default;
        return JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    public async Task<string> PostAsync<T>(string path, T value, string idToken)
    {
        using var response = await _http.PostAsJsonAsync(BuildUrl(path, idToken), value, JsonOptions);
        await EnsureSuccessAsync(response);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("name").GetString() ?? "";
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException($"Firebase database request failed ({(int)response.StatusCode}): {body}");
    }
}
