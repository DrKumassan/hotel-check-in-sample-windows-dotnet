// Hotel and Rental Guest Check-In backend (ASP.NET Core). Forwards images to the FaceOnLive service on port 8092.
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHttpClient<HotelRentalGuestCheckIn.Services.FaceVerifier>(client =>
    client.BaseAddress = new Uri(builder.Configuration["SdkService:BaseUrl"] ?? "http://127.0.0.1:8092"));

var app = builder.Build();

var frontend = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "frontend"));
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = frontend });
app.UseStaticFiles(new StaticFileOptions { FileProvider = frontend });
app.MapControllers();

app.Run();
