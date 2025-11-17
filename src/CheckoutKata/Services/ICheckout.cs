namespace CheckoutKata.Services;

/// <summary>
/// Describes the behaviour of a checkout service that can scan items
/// and calculate the total price of all scanned items.
/// </summary>
public interface ICheckout
{
    /// <summary>
    /// Records that an item with the given SKU has been scanned.
    /// </summary>
    /// <param name="item">The SKU of the item, e.g. "A" or "B".</param>
    void Scan(string item);

    /// <summary>
    /// Calculates the total price of all scanned items.
    /// </summary>
    /// <returns>The total price in whole currency units.</returns>
    int GetTotalPrice();
}
