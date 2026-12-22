namespace Invoicing;

// About this file: works out an invoice's totals. It has no tests yet: in this lab a custom
// agent writes them. The rules below are the team's rules for invoices.
public sealed class InvoiceCalculator
{
    public const decimal DiscountRate = 0.10m;   // 10% off ...
    public const decimal DiscountFrom = 1000m;   // ... for orders of 1,000 or more
    public const decimal TaxRate = 0.20m;        // 20% tax on the amount after discount

    /// <summary>
    /// Rules: every line needs a quantity of 1 or more and a price of 0 or more.
    /// Subtotal = sum of quantity x unit price. Orders of 1,000 or more get 10% off the subtotal.
    /// Tax is 20% of (subtotal - discount). Every amount is rounded to 2 decimals.
    /// </summary>
    public InvoiceTotals Calculate(IReadOnlyList<InvoiceLine> lines)
    {
        foreach (var line in lines)
        {
            if (line.Quantity < 1)
            {
                throw new ArgumentException($"Quantity must be 1 or more ({line.Item}).", nameof(lines));
            }

            if (line.UnitPrice < 0)
            {
                throw new ArgumentException($"Price can't be negative ({line.Item}).", nameof(lines));
            }
        }

        var subtotal = lines.Sum(l => l.Quantity * l.UnitPrice);
        var discount = subtotal >= DiscountFrom ? Round(subtotal * DiscountRate) : 0m;
        var tax = Round((subtotal - discount) * TaxRate);
        return new InvoiceTotals(Round(subtotal), discount, tax, Round(subtotal - discount + tax));
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
