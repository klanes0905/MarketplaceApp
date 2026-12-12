using System.Net.Http.Json;
using System.Text.Json;
using MarketplaceApp.Models;

namespace MarketplaceApp.Services;

public sealed class FirebaseAuthService
{
    private readonly HttpClient _http = new();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private sealed class AuthResponse
    {
        public string IdToken { get; set; } = "";
        public string LocalId { get; set; } = "";
        public string Email { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public int ExpiresIn { get; set; }
    }

    private sealed class ErrorEnvelope
    {
        public FirebaseError? Error { get; set; }
    }

    private sealed class FirebaseError
    {
        public string Message { get; set; } = "";
    }

    public async Task<UserProfile> RegisterAsync(string username, string email, string password)
    {
        var auth = await SendAuthRequestAsync(
            "accounts:signUp",
            new { email, password, returnSecureToken = true });

        await SecureStorage.Default.SetAsync("firebase_id_token", auth.IdToken);
        await SecureStorage.Default.SetAsync("firebase_user_id", auth.LocalId);
        await SecureStorage.Default.SetAsync("firebase_refresh_token", auth.RefreshToken);

        var profile = new UserProfile
        {
            UserId = auth.LocalId,
            Username = username,
            Email = auth.Email,
            DateCreated = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        var database = new FirebaseDatabaseService();
        await database.PutAsync($"users/{auth.LocalId}", profile, auth.IdToken);
        return profile;
    }

    public async Task<UserProfile> LoginAsync(string email, string password)
    {
        var auth = await SendAuthRequestAsync(
            "accounts:signInWithPassword",
            new { email, password, returnSecureToken = true });

        await SecureStorage.Default.SetAsync("firebase_id_token", auth.IdToken);
        await SecureStorage.Default.SetAsync("firebase_user_id", auth.LocalId);
        await SecureStorage.Default.SetAsync("firebase_refresh_token", auth.RefreshToken);

        var database = new FirebaseDatabaseService();
        var profile = await database.GetAsync<UserProfile>($"users/{auth.LocalId}", auth.IdToken);

        return profile ?? new UserProfile
        {
            UserId = auth.LocalId,
            Email = auth.Email,
            Username = auth.Email.Split('@')[0]
        };
    }

    private async Task<AuthResponse> SendAuthRequestAsync(string endpoint, object body)
    {
        if (FirebaseConfig.ApiKey.StartsWith("YOUR_", StringComparison.Ordinal))
            throw new InvalidOperationException("Add your Firebase Web API key in Services/FirebaseConfig.cs.");

        var url = $"https://identitytoolkit.googleapis.com/v1/{endpoint}?key={FirebaseConfig.ApiKey}";
        using var response = await _http.PostAsJsonAsync(url, body);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            var error = JsonSerializer.Deserialize<ErrorEnvelope>(json, JsonOptions);
            var message = error?.Error?.Message ?? "Firebase authentication failed.";
            throw new InvalidOperationException(TranslateFirebaseError(message));
        }

        return JsonSerializer.Deserialize<AuthResponse>(json, JsonOptions)
            ?? throw new InvalidOperationException("Firebase returned an empty response.");
    }

    private static string TranslateFirebaseError(string code) => code switch
    {
        "EMAIL_EXISTS" => "That email address is already registered.",
        "EMAIL_NOT_FOUND" or "INVALID_LOGIN_CREDENTIALS" => "Email or password is incorrect.",
        "INVALID_PASSWORD" => "Email or password is incorrect.",
        "WEAK_PASSWORD" => "Password must contain at least 6 characters.",
        "INVALID_EMAIL" => "Please enter a valid email address.",
        "USER_DISABLED" => "This account has been disabled.",
        _ => code.Replace('_', ' ')
    };

    public static async Task<string?> GetIdTokenAsync() =>
        await SecureStorage.Default.GetAsync("firebase_id_token");

    public static async Task<string?> GetUserIdAsync() =>
        await SecureStorage.Default.GetAsync("firebase_user_id");

    public static void Logout()
    {
        SecureStorage.Default.Remove("firebase_id_token");
        SecureStorage.Default.Remove("firebase_user_id");
        SecureStorage.Default.Remove("firebase_refresh_token");
    }
}
