// About this file: the parking fee rules from specs/001-parking-fees/spec.md.
namespace ParkingFees.Core;

public static class FeeCalculator
{
    public const int FreeMinutes = 30;
    public const int RatePerStartedHour = 20;
    public const int MostPerVisit = 150;

    public static int Minutes(TimeOnly entry, TimeOnly exit)
    {
        if (exit < entry)
        {
            throw new ArgumentException($"Exit {exit:HH:mm} is before entry {entry:HH:mm}.");
        }

        return (int)(exit - entry).TotalMinutes;
    }

    public static int Fee(TimeOnly entry, TimeOnly exit)
    {
        var minutes = Minutes(entry, exit);
        if (minutes <= FreeMinutes)
        {
            return 0;
        }

        var startedHours = (minutes + 59) / 60;
        return Math.Min(startedHours * RatePerStartedHour, MostPerVisit);
    }

    public static string Describe(TimeOnly entry, TimeOnly exit)
    {
        var minutes = Minutes(entry, exit);
        return $"Parked {minutes / 60} h {minutes % 60} min: Rs {Fee(entry, exit)}";
    }
}
