using Invoicing;

namespace Invoicing.Tests;

// Example of what the test-writer agent produces (yours will differ), after the fix in Task 4.
public sealed class InvoiceCalculatorTests
{
    private readonly InvoiceCalculator _calculator = new();

    [Fact]
    public void Small_order_has_no_discount_and_20_percent_tax()
    {
        var totals = _calculator.Calculate([new InvoiceLine("Notebook", 2, 50m)]);

        Assert.Equal(new InvoiceTotals(100m, 0m, 20m, 120m), totals);
    }

    [Fact]
    public void Order_just_under_1000_gets_no_discount()
    {
        var totals = _calculator.Calculate([new InvoiceLine("Chair", 1, 999.99m)]);

        Assert.Equal(0m, totals.Discount);
    }

    [Fact]
    public void Order_of_exactly_1000_gets_10_percent_off()
    {
        var totals = _calculator.Calculate([new InvoiceLine("Desk", 1, 1000m)]);

        Assert.Equal(new InvoiceTotals(1000m, 100m, 180m, 1080m), totals);
    }

    [Fact]
    public void Lines_are_added_together()
    {
        var totals = _calculator.Calculate([new InvoiceLine("Pen", 3, 2.5m), new InvoiceLine("Pad", 2, 4m)]);

        Assert.Equal(15.5m, totals.Subtotal);
    }

    [Fact]
    public void Amounts_are_rounded_to_2_decimals()
    {
        var totals = _calculator.Calculate([new InvoiceLine("Cable", 1, 0.05m)]);

        Assert.Equal(0.01m, totals.Tax);
    }

    [Fact]
    public void Empty_invoice_is_all_zero()
    {
        Assert.Equal(new InvoiceTotals(0m, 0m, 0m, 0m), _calculator.Calculate([]));
    }

    [Fact]
    public void Quantity_of_zero_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => _calculator.Calculate([new InvoiceLine("Pen", 0, 2m)]));
    }

    [Fact]
    public void Negative_price_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => _calculator.Calculate([new InvoiceLine("Refund", 1, -5m)]));
    }
}
