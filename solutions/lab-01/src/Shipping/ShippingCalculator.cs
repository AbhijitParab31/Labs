namespace Shipping;

// About this file: works out what it costs to ship a parcel. All prices are made up.
// Cost() is finished. CostOn() is the lab: you build it with Copilot.
public sealed class ShippingCalculator
{
    public const decimal BasePrice = 50m;   // every parcel
    public const decimal PricePerKg = 10m;  // per started kilogram: 2.5 kg counts as 3

    /// <summary>The price of a parcel: base price, plus each started kilogram; express doubles it.</summary>
    public decimal Cost(Parcel parcel)
    {
        if (parcel.WeightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(parcel), "Weight must be more than 0 kg.");
        }

        var kilograms = Math.Ceiling(parcel.WeightKg);
        var cost = BasePrice + kilograms * PricePerKg;
        return parcel.Express ? cost * 2 : cost;
    }

    /// <summary>The price when the parcel ships on a given date: 25% more on Saturday and Sunday.</summary>
    public decimal CostOn(Parcel parcel, DateOnly shipDate)
    {
        var cost = Cost(parcel);
        var weekend = shipDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        return weekend ? Math.Round(cost * 1.25m, 2, MidpointRounding.AwayFromZero) : cost;
    }
}
