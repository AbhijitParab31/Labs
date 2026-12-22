using Shipping;

namespace Shipping.Tests;

// The lab's goal. These 4 tests FAIL until CostOn() is built. Don't change them: change the code.
// The rule: on Saturday and Sunday a parcel costs 25% more than Cost(); other days it costs the same.
// The result is rounded to 2 decimals. A weight of 0 or less is rejected, as in Cost().
public sealed class GoalTests
{
    private readonly ShippingCalculator _calculator = new();

    [Fact]
    public void Weekday_costs_the_same_as_Cost()
    {
        Assert.Equal(80m, _calculator.CostOn(new Parcel(2.5m), new DateOnly(2026, 3, 11))); // Wednesday
    }

    [Fact]
    public void Saturday_costs_25_percent_more()
    {
        Assert.Equal(100m, _calculator.CostOn(new Parcel(2.5m), new DateOnly(2026, 3, 14))); // Saturday
    }

    [Fact]
    public void Sunday_express_costs_25_percent_more()
    {
        Assert.Equal(150m, _calculator.CostOn(new Parcel(1m, Express: true), new DateOnly(2026, 3, 15))); // Sunday
    }

    [Fact]
    public void Zero_weight_is_rejected_on_any_day()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.CostOn(new Parcel(0m), new DateOnly(2026, 3, 14)));
    }
}
