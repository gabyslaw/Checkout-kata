using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace CheckoutKata.Tests
{
    /// <summary>
    /// Initial checkout total tests.
    /// Trying to define the simplest behaviour:
    /// an empty checkout should have a total price of zero.
    /// </summary>
    public sealed class CheckoutTotalTests
    {
        [Fact]
        public void GetTotalPrice_WhenNoItemsHaveBeenScanned_ShouldReturnZero()
        {
            // ARRANGE
            ICheckout checkout = null!; // expected to fail

            // ACT
            var total = checkout.GetTotalPrice();

            // ASSERT
            Assert.Equal(0, total);
        }
    }
}