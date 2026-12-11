using Microsoft.AspNetCore.Mvc;
using HotelRentalGuestCheckIn.Services;

namespace HotelRentalGuestCheckIn.Controllers;

[ApiController]
[Route("api/verify")]
public class VerifyController(FaceVerifier service) : ControllerBase
{
    private const string UseCase = "hotel-rental-guest-check-in";

    [HttpPost]
    public async Task<IActionResult> Post([FromForm] IFormFile image)
    {
        if (image is null || image.Length == 0)
            return BadRequest(new { error = "image is required" });

        using var stream = new MemoryStream();
        await image.CopyToAsync(stream);

        try
        {
            var result = await service.VerifyAsync(stream.ToArray(), UseCase);
            return Ok(result);
        }
        catch (NotImplementedException ex)
        {
            return StatusCode(501, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(503, new { error = "SDK service unreachable: " + ex.Message });
        }
    }
}
