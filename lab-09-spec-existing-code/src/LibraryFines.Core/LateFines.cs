// About this file: the late-fine rules from specs/001-late-fines/spec.md.
// Rs 5 for each day a book is late, never more than Rs 100 for one book.
namespace LibraryFines.Core;

public static class LateFines
{
    public const int PerDay = 5;
    public const int MostPerBook = 100;

    public static int DaysLate(DateOnly due, DateOnly returned) =>
        returned <= due ? 0 : returned.DayNumber - due.DayNumber;

    public static int Fine(DateOnly due, DateOnly returned) =>
        Math.Min(DaysLate(due, returned) * PerDay, MostPerBook);

    public static string Describe(DateOnly due, DateOnly returned)
    {
        var days = DaysLate(due, returned);
        return days == 0
            ? "On time: Rs 0"
            : $"{days} {(days == 1 ? "day" : "days")} late: Rs {Fine(due, returned)}";
    }
}
