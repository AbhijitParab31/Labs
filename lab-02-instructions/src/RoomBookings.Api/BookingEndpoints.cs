using Microsoft.AspNetCore.Http.HttpResults;

namespace RoomBookings.Api;

// About this file: the HTTP layer. Maps each /api route to a BookingService method.
public static class BookingEndpoints
{
    public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");
        api.MapGet("/rooms", GetRooms);
        api.MapGet("/bookings", GetBookings);
        api.MapPost("/bookings", Create);
        return app;
    }

    internal static Ok<IReadOnlyList<Room>> GetRooms(BookingService service) => TypedResults.Ok(service.GetRooms());

    internal static Ok<IReadOnlyList<Booking>> GetBookings(BookingService service) => TypedResults.Ok(service.GetBookings());

    // Lab 2: this endpoint accepts almost anything. Your instructions files will tell Copilot
    // how this team wants bad input and double bookings handled.
    internal static Results<Created<Booking>, NotFound> Create(NewBooking input, BookingService service)
    {
        if (input.RoomId is null || service.FindRoom(input.RoomId) is null)
        {
            return TypedResults.NotFound();
        }

        var booking = service.Add(input.RoomId, input.Start ?? DateTime.Now, input.End ?? DateTime.Now, input.Title ?? "");
        return TypedResults.Created($"/api/bookings/{booking.Id}", booking);
    }
}
