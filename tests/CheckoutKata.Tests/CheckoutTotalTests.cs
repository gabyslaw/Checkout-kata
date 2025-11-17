using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using CheckoutKata.Services;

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
            ICheckout checkout = new Checkout();

            // ACT
            var total = checkout.GetTotalPrice();

            // ASSERT
            Assert.Equal(0, total);
        }

        [Fact]
        public void GetTotalPrice_WhenSingleAIsScanned_ShouldReturn50()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("A");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(50, total);
        }

        [Fact]
        public void GetTotalPrice_WhenSingleBIsScanned_ShouldReturn30()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("B");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(30, total);
        }

        [Fact]
        public void GetTotalPrice_WhenSingleCIsScanned_ShouldReturn20()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("C");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(20, total);
        }

        [Fact]
        public void GetTotalPrice_WhenSingleDIsScanned_ShouldReturn15()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("D");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(15, total);
        }



        // --- SPECIAL PRICING TESTS ---

        [Fact]
        public void GetTotalPrice_WhenThreeAItemsScanned_ShouldApplySpecialPrice130()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("A");
            checkout.Scan("A");
            checkout.Scan("A");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(130, total);
        }

        [Fact]
        public void GetTotalPrice_WhenFourAItemsScanned_ShouldApplySpecialPrice130PlusUnit50()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("A");
            checkout.Scan("A");
            checkout.Scan("A");
            checkout.Scan("A");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(180, total); // 130 + 50
        }

        [Fact]
        public void GetTotalPrice_WhenTwoBItemsScanned_ShouldApplySpecialPrice45()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("B");
            checkout.Scan("B");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(45, total);
        }

        [Fact]
        public void GetTotalPrice_WhenThreeBItemsScanned_ShouldApplySpecialPrice45PlusUnit30()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("B");
            checkout.Scan("B");
            checkout.Scan("B");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(75, total); // 45 + 30
        }

        [Fact]
        public void GetTotalPrice_WhenMixedBABItemsAreScanned_ShouldReturn95()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("B");
            checkout.Scan("A");
            checkout.Scan("B");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(95, total); // B+B=45 (special), A=50 => 95
        }

        [Fact]
        public void GetTotalPrice_WhenABAAScanned_ShouldReturn160()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("A");
            checkout.Scan("B");
            checkout.Scan("A");
            checkout.Scan("A");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(160, total); // AAA = 130, B = 30 => 160
        }


        [Fact]
        public void GetTotalPrice_WhenABCDScanned_ShouldReturn115()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            checkout.Scan("A");
            checkout.Scan("B");
            checkout.Scan("C");
            checkout.Scan("D");

            // Act
            var total = checkout.GetTotalPrice();

            // Assert
            Assert.Equal(115, total);
        }

        [Fact]
        public void Scan_WhenInvalidSKUIsProvided_ShouldThrowArgumentException()
        {
            // Arrange
            ICheckout checkout = new Checkout();

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => checkout.Scan("Z"));
            Assert.Contains("Unknown SKU", ex.Message);
        }


    }

}