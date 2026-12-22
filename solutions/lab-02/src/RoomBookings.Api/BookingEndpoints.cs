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

    internal static Results<Created<Booking>, NotFound, ValidationProblem, ProblemHttpResult> Create(
        NewBooking input, BookingService service)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(input.RoomId)) errors["roomId"] = ["Room is required."];
        if (string.IsNullOrWhiteSpace(input.Title)) errors["title"] = ["Title is required."];
        if (input.Start is null) errors["start"] = ["Start is required."];
        if (input.End is null) errors["end"] = ["End is required."];
        if (input.Start is { } s && input.End is { } e && e <= s) errors["end"] = ["End must be after start."];
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        if (service.FindRoom(input.RoomId!) is null)
        {
            return TypedResults.NotFound();
        }

        if (service.Overlaps(input.RoomId!, input.Start!.Value, input.End!.Value))
        {
            return TypedResults.Problem("The room is already booked at that time.", statusCode: StatusCodes.Status409Conflict);
        }

        var booking = service.Add(input.RoomId!, input.Start!.Value, input.End!.Value, input.Title!.Trim());
        return TypedResults.Created($"/api/bookings/{booking.Id}", booking);
    }
}
