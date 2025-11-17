namespace CheckoutKata.Models;

/// <summary>
/// Represents the pricing configuration for a single SKU.
/// Includes the normal unit price and an optional special price.
/// </summary>
public sealed record PricingRule(
    string Sku,
    int UnitPrice,
    SpecialPrice? SpecialPrice = null);