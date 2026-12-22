using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RoomBookings.Tests;

// The lab's goal. The first 3 tests FAIL until POST /api/bookings follows the team's rules.
// The last one passes from the start and must keep passing. Don't change these tests: change the code.
public sealed class GoalTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task End_before_start_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/bookings",
            new { roomId = "R2", start = "2026-03-11T11:00:00", end = "2026-03-11T10:00:00", title = "Backwards" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Missing_title_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/bookings",
            new { roomId = "R2", start = "2026-03-11T13:00:00", end = "2026-03-11T14:00:00" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Overlapping_booking_returns_409()
    {
        // "Sprint planning" has R1 from 09:00 to 10:00 on 10 March.
        var response = await _client.PostAsJsonAsync("/api/bookings",
            new { roomId = "R1", start = "2026-03-10T09:30:00", end = "2026-03-10T10:30:00", title = "Overlaps" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Back_to_back_booking_is_allowed()
    {
        // Starts exactly when "Design review" in R2 ends (15:30), so it does not overlap.
        var response = await _client.PostAsJsonAsync("/api/bookings",
            new { roomId = "R2", start = "2026-03-10T15:30:00", end = "2026-03-10T16:00:00", title = "Retro" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
