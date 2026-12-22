using Shipping;

namespace Shipping.Tests;

// Tests for the finished Cost() method. They pass from the start.
public sealed class ShippingCalculatorTests
{
    private readonly ShippingCalculator _calculator = new();

    [Fact]
    public void Each_started_kilogram_is_charged()
    {
        Assert.Equal(80m, _calculator.Cost(new Parcel(2.5m)));
    }

    [Fact]
    public void Express_doubles_the_price()
    {
        Assert.Equal(120m, _calculator.Cost(new Parcel(1m, Express: true)));
    }

    [Fact]
    public void Zero_weight_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Cost(new Parcel(0m)));
    }
}
