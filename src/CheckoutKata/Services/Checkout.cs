using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CheckoutKata.Services
{
    /// <summary>
    /// Checkout implementation responsible for tracking scanned items
    /// and calculating their total price with support for special offers.
    /// </summary>
    public sealed class Checkout : ICheckout
    {
        // Stores scanned items (e.g. ["A", "B", "C"])
        private readonly List<string> _scannedItems = new();

        // Normal prices per single unit.
        private readonly Dictionary<string, int> _unitPrices = new()
        {
            { "A", 50 },
            { "B", 30 },
            { "C", 20 },
            { "D", 15 }
        };

        // Special offer pricing rules.
        private readonly Dictionary<string, (int Quantity, int Price)> _specialOffers = new()
        {
            { "A", (3, 130) },
            { "B", (2, 45) }
        };

        public void Scan(string item)
        {
            // Validate SKU before stroing it
            if (!_unitPrices.ContainsKey(item))
            {
                throw new ArgumentException($"Unknown SKU '{item}'. No price defined.", nameof(item));
            }

            _scannedItems.Add(item);
        }

         public int GetTotalPrice()
        {
            var total = 0;

             // First, I am counting how many items of each SKU were scanned.
            var itemCounts = new Dictionary<string, int>();
            foreach (var item in _scannedItems)
            {
                if (!itemCounts.ContainsKey(item))
                    itemCounts[item] = 0;

                itemCounts[item]++;
            }

            // I then calculate price per SKU using unit pricing and specials.
            foreach (var (sku, count) in itemCounts)
            {
                // If SKU doesn't exist, error out.
                if (!_unitPrices.TryGetValue(sku, out var unitPrice))
                    throw new ArgumentException($"Unknown SKU '{sku}'.");

                // If there is a special offer, apply it first.
                if (_specialOffers.TryGetValue(sku, out var special))
                {
                    var bundleQuantity = special.Quantity;
                    var bundlePrice = special.Price;

                    // Number of bundles like for AAAA is 4 / 3 = 1 bundle
                    var numberOfBundles = count / bundleQuantity;

                    // Remainder items like for AAAA is 4 % 3 = 1 remaining)
                    var remainder = count % bundleQuantity;

                    total += (numberOfBundles * bundlePrice) + (remainder * unitPrice);
                }
                else
                {
                    // No special price for this item means standard unit pricing
                    total += count * unitPrice;
                }
            }

            return total;
        }
    }
}