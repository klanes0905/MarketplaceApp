
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MarketplaceApp.Services;

public sealed class CloudinaryImageService
{
    private static readonly HttpClient Http = new();

    public async Task<string> UploadImageAsync(FileResult image)
    {
        var result = await UploadImageWithDetailsAsync(image);
        return result.SecureUrl;
    }

    public async Task<CloudinaryUploadResult> UploadImageWithDetailsAsync(
        FileResult image)
    {
        var uploadUrl =
            $"https://api.cloudinary.com/v1_1/{CloudinaryConfig.CloudName}/image/upload";

        using var form = new MultipartFormDataContent();

        form.Add(
            new StringContent(CloudinaryConfig.UploadPreset),
            "upload_preset");

        await using var stream = await image.OpenReadAsync();
        using var fileContent = new StreamContent(stream);

        var contentType = string.IsNullOrWhiteSpace(image.ContentType)
            ? "image/jpeg"
            : image.ContentType;

        fileContent.Headers.ContentType =
            MediaTypeHeaderValue.Parse(contentType);

        form.Add(fileContent, "file", image.FileName);

        using var response = await Http.PostAsync(uploadUrl, form);
        var responseText = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Cloudinary upload failed: {responseText}");
        }

        var result =
            JsonSerializer.Deserialize<CloudinaryUploadResponse>(
                responseText);

        if (string.IsNullOrWhiteSpace(result?.SecureUrl) ||
            string.IsNullOrWhiteSpace(result.PublicId))
        {
            throw new Exception(
                "Cloudinary did not return the image URL and public ID.");
        }

        return new CloudinaryUploadResult
        {
            SecureUrl = result.SecureUrl,
            PublicId = result.PublicId
        };
    }

    private sealed class CloudinaryUploadResponse
    {
        [JsonPropertyName("secure_url")]
        public string SecureUrl { get; set; } = "";

        [JsonPropertyName("public_id")]
        public string PublicId { get; set; } = "";
    }
}

public sealed class CloudinaryUploadResult
{
    public string SecureUrl { get; set; } = "";
    public string PublicId { get; set; } = "";
}
