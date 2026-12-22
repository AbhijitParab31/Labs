namespace RoomBookings.Api;

// About this file: the data shapes. All data in this lab is made up.
public sealed record Room(string Id, string Name, int Seats);

public sealed record Booking(int Id, string RoomId, DateTime Start, DateTime End, string Title);

/// <summary>What a caller sends to book a room. Fields can be null so the API can say which one is missing.</summary>
public sealed record NewBooking(string? RoomId, DateTime? Start, DateTime? End, string? Title);
