using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ShopApp;

namespace ShopApp.Tests
{
    [TestClass]
    public class OrderServiceTests
    {
        private OrderService _orderService;

        [TestInitialize]
        public void Setup()
        {
            _orderService = new OrderService();
        }


        [TestMethod]
        public void CalculateTotal_NoDiscount_ReturnsCorrectTotal()
        {
            
            decimal productPrice = 100;
            int quantity = 2;
            int discountPercent = 0;
            decimal deliveryPrice = 50;

            
            decimal result = _orderService.CalculateTotal(productPrice, quantity, discountPercent, deliveryPrice);

            
            Assert.AreEqual(250, result);
        }

        [TestMethod]
        public void CalculateTotal_WithDiscount_ReturnsCorrectTotal()
        {
            decimal result = _orderService.CalculateTotal(1000, 2, 10, 100);
            Assert.AreEqual(1900, result);
        }

        [TestMethod]
        public void CalculateTotal_ZeroDelivery_ReturnsCorrectTotal()
        {
            decimal result = _orderService.CalculateTotal(500, 1, 0, 0);
            Assert.AreEqual(500, result);
        }

        [TestMethod]
        public void CalculateTotal_FreeDeliveryWhenTotalAbove5000_DeliveryBecomesZero()
        {
            decimal result = _orderService.CalculateTotal(6000, 1, 0, 200);
            Assert.AreEqual(6000, result);
        }

        [TestMethod]
        public void CalculateTotal_QuantityEqualsOne_WorksCorrectly()
        {
            decimal result = _orderService.CalculateTotal(150, 1, 20, 30);
            Assert.AreEqual(150, result);
        }

        [TestMethod]
        public void CalculateTotal_DiscountZeroPercent_NoDiscountApplied()
        {
            decimal result = _orderService.CalculateTotal(200, 3, 0, 40);
            Assert.AreEqual(640, result);
        }

        [TestMethod]
        public void CalculateTotal_Discount100Percent_FullDiscount()
        {
            decimal result = _orderService.CalculateTotal(1000, 1, 100, 50);
            Assert.AreEqual(50, result);
        }
        [TestMethod]
        public void CalculateTotal_ProductPriceZero_ReturnsDeliveryPlusOne()
        {
            decimal result = _orderService.CalculateTotal(0, 5, 0, 100);
            Assert.AreEqual(100, result);
        }

        [TestMethod]
        public void CalculateTotal_QuantityZero_ReturnsDeliveryPlusOne()
        {
            decimal result = _orderService.CalculateTotal(100, 0, 10, 50);
            Assert.AreEqual(50, result);
        }


        [TestMethod]
        public void CalculateTotal_TotalExactly5000_DeliveryNotFree()
        {
            decimal result = _orderService.CalculateTotal(5000, 1, 0, 100);
            Assert.AreEqual(5100, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateTotal_NegativeProductPrice_ThrowsException()
        {
            _orderService.CalculateTotal(-10, 1, 0, 50);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateTotal_NegativeQuantity_ThrowsException()
        {
            _orderService.CalculateTotal(100, -1, 0, 50);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateTotal_NegativeDiscount_ThrowsException()
        {
            _orderService.CalculateTotal(100, 1, -5, 50);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateTotal_DiscountGreaterThan100_ThrowsException()
        {
            _orderService.CalculateTotal(100, 1, 150, 50);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateTotal_NegativeDeliveryPrice_ThrowsException()
        {
            _orderService.CalculateTotal(100, 1, 0, -20);
        }
    }
}