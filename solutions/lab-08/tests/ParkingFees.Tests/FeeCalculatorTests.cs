using ParkingFees.Core;

namespace ParkingFees.Tests;

public sealed class FeeCalculatorTests
{
    private static TimeOnly T(string hhmm) => TimeOnly.Parse(hhmm);

    [Fact]
    public void Up_to_30_minutes_is_free() => Assert.Equal(0, FeeCalculator.Fee(T("09:00"), T("09:25")));

    [Fact]
    public void Exactly_30_minutes_is_free() => Assert.Equal(0, FeeCalculator.Fee(T("09:00"), T("09:30")));

    [Fact]
    public void Thirty_one_minutes_is_one_started_hour() => Assert.Equal(20, FeeCalculator.Fee(T("09:00"), T("09:31")));

    [Fact]
    public void One_hour_ten_minutes_is_two_started_hours() => Assert.Equal(40, FeeCalculator.Fee(T("09:00"), T("10:10")));

    [Fact]
    public void Nine_hours_is_capped_at_150() => Assert.Equal(150, FeeCalculator.Fee(T("08:00"), T("17:00")));

    [Fact]
    public void Exit_before_entry_is_refused()
    {
        var refused = false;
        try { FeeCalculator.Fee(T("10:00"), T("09:00")); }
        catch (ArgumentException) { refused = true; }
        Assert.True(refused);
    }

    [Fact]
    public void Describe_matches_the_request() =>
        Assert.Equal("Parked 1 h 10 min: Rs 40", FeeCalculator.Describe(T("09:00"), T("10:10")));
}
