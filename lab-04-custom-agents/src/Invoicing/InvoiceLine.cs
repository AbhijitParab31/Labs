namespace Invoicing;

/// <summary>One line on an invoice: how many, and the price of one. All data is made up.</summary>
public sealed record InvoiceLine(string Item, int Quantity, decimal UnitPrice);

/// <summary>The numbers printed at the bottom of an invoice.</summary>
public sealed record InvoiceTotals(decimal Subtotal, decimal Discount, decimal Tax, decimal Total);
