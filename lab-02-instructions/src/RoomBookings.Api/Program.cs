using RoomBookings.Api;

// About this file: start-up. Registers BookingService (one shared instance, data in memory)
// and maps the /api endpoints. Runs on http://localhost:5080.
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<BookingService>();

var app = builder.Build();
app.MapBookingEndpoints();
app.Run();

public partial class Program { }
