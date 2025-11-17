using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CheckoutKata.Services
{
    /// <summary>
    /// Checkout implementation responsible for tracking scanned items
    /// and calculating their total price.
    /// </summary>
    public sealed class Checkout : ICheckout
    {
        // Stores scanned items (e.g. ["A", "B", "C"])
        private readonly List<string> _scannedItems = new();

        // Simple price table for unit prices.
        // Special pricing will be added later.
        private readonly Dictionary<string, int> _unitPrices = new()
        {
            { "A", 50 },
            { "B", 30 },
            { "C", 20 },
            { "D", 15 }
        };

        public void Scan(string item)
        {
            // For now, simply record the item. I will do validation later
            _scannedItems.Add(item);
        }

         public int GetTotalPrice()
        {
            var total = 0;

            // Calculate price by summing unit prices for each scanned SKU
            foreach (var item in _scannedItems)
            {
                // Doing dictionary lookup that should throw error if an SKU doesn't exist
                if (!_unitPrices.TryGetValue(item, out var unitPrice))
                {
                    throw new ArgumentException($"Unknown SKU '{item}'. No price defined.");
                }

                total += unitPrice;
            }

            return total;
        }
    }
}