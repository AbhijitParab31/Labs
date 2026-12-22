namespace Shipping;

/// <summary>A parcel to ship. WeightKg must be more than 0. Express parcels cost double.</summary>
public sealed record Parcel(decimal WeightKg, bool Express = false);
