using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseApp.Services;

namespace WarehouseApp.Tests
{
    [TestClass]
    public class ProductCalculatorTests
    {
        [TestMethod]
        public void CalculateTotal_ValidPriceAndQuantity_Returns42()
        {
            var result = ProductCalculator.CalculateTotal(10.5m, 4);
            Assert.AreEqual(42m, result);
        }

        [TestMethod]
        public void CalculateTotal_ZeroPrice_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                ProductCalculator.CalculateTotal(0m, 4));
        }

        [TestMethod]
        public void CalculateTotal_NegativeQuantity_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                ProductCalculator.CalculateTotal(10m, -1));
        }

        [DataTestMethod]
        [DataRow(100.0, 0, 100.0)]
        [DataRow(100.0, 100, 0.0)]
        [DataRow(100.0, 25, 75.0)]
        public void ApplyDiscount_ValidPercent_ReturnsDiscountedPrice(
            double price, int percent, double expected)
        {
            var actual = ProductCalculator.ApplyDiscount((decimal)price, percent);
            Assert.AreEqual((decimal)expected, actual);
        }

        [DataTestMethod]
        [DataRow(-1)]
        [DataRow(101)]
        public void ApplyDiscount_PercentOutOfRange_ThrowsArgumentOutOfRangeException(int percent)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                ProductCalculator.ApplyDiscount(100m, percent));
        }

        [DataTestMethod]
        [DataRow(0, "Нет в наличии")]
        [DataRow(1, "Мало")]
        [DataRow(5, "Мало")]
        [DataRow(6, "В наличии")]
        public void GetStockStatus_VariousQuantities_ReturnsExpectedStatus(
            int quantity, string expected)
        {
            Assert.AreEqual(expected, ProductCalculator.GetStockStatus(quantity));
        }

        // PR-1: граничные значения скидки по количеству.
        [DataTestMethod]
        [DataRow(0, 0)]
        [DataRow(9, 0)]
        [DataRow(10, 5)]
        [DataRow(49, 5)]
        [DataRow(50, 10)]
        [DataRow(51, 10)]
        public void GetDiscountPercentByQuantity_BoundaryValues_ReturnsExpected(
            int quantity, int expected)
        {
            Assert.AreEqual(expected,
                ProductCalculator.GetDiscountPercentByQuantity(quantity));
        }

        [TestMethod]
        public void GetDiscountPercentByQuantity_NegativeQuantity_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                ProductCalculator.GetDiscountPercentByQuantity(-1));
        }

        // PR-2: контроль малого остатка.
        [DataTestMethod]
        [DataRow(0, false)]
        [DataRow(1, true)]
        [DataRow(5, true)]
        [DataRow(6, false)]
        public void IsLowStock_BoundaryValues_ReturnsExpected(
            int quantity, bool expected)
        {
            Assert.AreEqual(expected, ProductCalculator.IsLowStock(quantity));
        }

        [TestMethod]
        public void IsLowStock_NegativeQuantity_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                ProductCalculator.IsLowStock(-1));
        }
    }
}
