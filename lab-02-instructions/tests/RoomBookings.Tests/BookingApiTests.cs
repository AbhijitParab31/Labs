using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomBookings.Api;

namespace RoomBookings.Tests;

// Tests for what already works. They pass from the start.
public sealed class BookingApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_rooms_returns_three_rooms()
    {
        var rooms = await _client.GetFromJsonAsync<List<Room>>("/api/rooms");

        Assert.NotNull(rooms);
        Assert.Equal(3, rooms.Count);
    }

    [Fact]
    public async Task Valid_booking_returns_201()
    {
        var response = await _client.PostAsJsonAsync("/api/bookings",
            new { roomId = "R3", start = "2026-03-12T09:00:00", end = "2026-03-12T10:00:00", title = "1:1" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_room_returns_404()
    {
        var response = await _client.PostAsJsonAsync("/api/bookings",
            new { roomId = "R9", start = "2026-03-12T09:00:00", end = "2026-03-12T10:00:00", title = "Nowhere" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
