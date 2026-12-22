using Invoicing;

namespace Invoicing.Tests;

// About this file: one example test, in the team's style. Your test-writer agent adds the rest.
public sealed class InvoiceCalculatorTests
{
    private readonly InvoiceCalculator _calculator = new();

    [Fact]
    public void Small_order_has_no_discount_and_20_percent_tax()
    {
        var totals = _calculator.Calculate([new InvoiceLine("Notebook", 2, 50m)]);

        Assert.Equal(new InvoiceTotals(100m, 0m, 20m, 120m), totals);
    }
}
