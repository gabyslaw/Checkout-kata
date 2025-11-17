using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CheckoutKata.Services
{
    /// <summary>
    /// Basic implementation of the ICheckout interface.
    /// For now, this only supports returning 0 when no items have been scanned,
    /// which is enough to satisfy my first TDD test.
    /// I will sort it out later
    /// </summary>
    public sealed class Checkout : ICheckout
    {
        // This list will normally store scanned SKU values.
        // It stays empty until Scan() is used.
        private readonly List<string> _scannedItems = new();

        public void Scan(string item)
        {
            // For now, simply record the item. I will do validation later
            _scannedItems.Add(item);
        }

        public int GetTotalPrice()
        {
            // Since my first test checks only for an empty checkout,
            // the simplest correct behaviour is to return 0.
            // I will ad pricing logic later after I write tests for it
            return 0;
        }
    }
}