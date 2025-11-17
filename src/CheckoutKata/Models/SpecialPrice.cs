namespace CheckoutKata.Models;

/// <summary>
/// Represents a multi-buy special offer such as "3 items for 130".
/// </summary>
public sealed record SpecialPrice(int Quantity, int Price);