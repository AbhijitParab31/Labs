using LibraryFines.Core;

namespace LibraryFines.Tests;

public sealed class LateFinesTests
{
    private static DateOnly D(int month, int day) => new(2027, month, day);

    [Fact]
    public void Returned_on_the_due_date_is_free() => Assert.Equal(0, LateFines.Fine(D(1, 4), D(1, 4)));

    [Fact]
    public void Returned_early_is_free() => Assert.Equal(0, LateFines.Fine(D(1, 6), D(1, 4)));

    [Fact]
    public void Returned_early_is_zero_days_late() => Assert.Equal(0, LateFines.DaysLate(D(1, 6), D(1, 4)));

    [Fact]
    public void One_day_late_costs_5() => Assert.Equal(5, LateFines.Fine(D(1, 5), D(1, 6))); // Tue to Wed

    [Fact]
    public void Three_days_late_costs_15() => Assert.Equal(15, LateFines.Fine(D(1, 4), D(1, 7))); // Mon to Thu

    [Fact]
    public void The_fine_is_never_more_than_100() => Assert.Equal(100, LateFines.Fine(D(1, 4), D(2, 4)));

    [Fact]
    public void Describe_says_days_and_rupees() => Assert.Equal("3 days late: Rs 15", LateFines.Describe(D(1, 4), D(1, 7)));
}
