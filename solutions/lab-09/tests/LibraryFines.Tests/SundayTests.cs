using LibraryFines.Core;

namespace LibraryFines.Tests;

// T1 pinned what the app did before the change (3 days, 2 days); T2 changed these to the new numbers.
public sealed class SundayTests
{
    private static DateOnly D(int month, int day) => new(2027, month, day);

    [Fact]
    public void Due_Friday_back_Monday_is_2_days() => Assert.Equal(2, LateFines.DaysLate(D(1, 8), D(1, 11)));

    [Fact]
    public void Due_Friday_back_Monday_costs_10() => Assert.Equal(10, LateFines.Fine(D(1, 8), D(1, 11)));

    [Fact]
    public void Due_Saturday_back_Monday_is_1_day() => Assert.Equal(1, LateFines.DaysLate(D(1, 9), D(1, 11)));
}
