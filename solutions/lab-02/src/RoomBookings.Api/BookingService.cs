namespace RoomBookings.Api;

// About this file: the rooms and bookings, kept in memory, and the rules about them.
public sealed class BookingService
{
    private readonly List<Room> _rooms =
    [
        new("R1", "Harbour", 6),
        new("R2", "Summit", 12),
        new("R3", "Studio", 4),
    ];

    private readonly List<Booking> _bookings =
    [
        new(1, "R1", new DateTime(2026, 3, 10, 9, 0, 0), new DateTime(2026, 3, 10, 10, 0, 0), "Sprint planning"),
        new(2, "R2", new DateTime(2026, 3, 10, 14, 0, 0), new DateTime(2026, 3, 10, 15, 30, 0), "Design review"),
    ];

    private readonly Lock _gate = new();

    public IReadOnlyList<Room> GetRooms() => _rooms;

    public Room? FindRoom(string id) =>
        _rooms.FirstOrDefault(r => string.Equals(r.Id, id, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Booking> GetBookings()
    {
        lock (_gate)
        {
            return _bookings.OrderBy(b => b.Start).ToList();
        }
    }

    /// <summary>True when the room already has a booking that overlaps this time.</summary>
    public bool Overlaps(string roomId, DateTime start, DateTime end)
    {
        lock (_gate)
        {
            return _bookings.Any(b =>
                string.Equals(b.RoomId, roomId, StringComparison.OrdinalIgnoreCase) && start < b.End && b.Start < end);
        }
    }

    public Booking Add(string roomId, DateTime start, DateTime end, string title)
    {
        lock (_gate)
        {
            var booking = new Booking(_bookings.Max(b => b.Id) + 1, roomId, start, end, title);
            _bookings.Add(booking);
            return booking;
        }
    }
}
