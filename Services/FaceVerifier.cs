using System.Net.Http.Json;
using System.Text.Json;

namespace HotelRentalGuestCheckIn.Services;

public record VerificationResult(bool Passed, string Message);

// Calls the on-premise Face Recognition service. Set Reference:ImagePath in appsettings.json.
public class FaceVerifier(HttpClient http, IConfiguration config)
{
    public async Task<VerificationResult> VerifyAsync(byte[] imageBytes, string useCase)
    {
        var referencePath = config["Reference:ImagePath"]
            ?? throw new NotImplementedException("Set Reference:ImagePath in appsettings.json.");
        var reference = await File.ReadAllBytesAsync(referencePath);

        using var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(reference), "image1", "reference.jpg");
        form.Add(new ByteArrayContent(imageBytes), "image2", "probe.jpg");

        using var response = await http.PostAsync("/api/v1/faces/compare", form);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var success = json.RootElement.TryGetProperty("success", out var s) && s.GetBoolean();
        // TODO: read the verdict from result and apply your threshold (see the Face Recognition API reference).
        return new VerificationResult(success, $"{useCase}: {(success ? "compared" : "failed")}");
    }
}
