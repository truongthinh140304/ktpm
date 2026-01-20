using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace BTTUAN4
{
    // Hàm Power tính x^n bằng đệ quy
    public class PowerCalculator
    {
        public static double Power(double x, int n)
        {
            if (n == 0)
                return 1.0;
            else if (n > 0)
                return x * Power(x, n - 1);
            else
                return Power(x, n + 1) / x;
        }
    }

    [TestClass]
    public class Bai1Tests
    {
        // Test case: n = 0 (trả về 1)
        [TestMethod]
        public void Power_NEqualsZero_ReturnsOne()
        {
            // Arrange
            double x = 5.0;
            int n = 0;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(1.0, result);
        }

        [TestMethod]
        public void Power_XEqualsZero_NEqualsZero_ReturnsOne()
        {
            // Arrange
            double x = 0.0;
            int n = 0;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(1.0, result);
        }

        // Test case: n > 0 (số mũ dương)
        [TestMethod]
        public void Power_PositiveExponent_ReturnsCorrectValue()
        {
            // Arrange
            double x = 2.0;
            int n = 3;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(8.0, result, 0.0001);
        }

        [TestMethod]
        public void Power_PositiveExponent_XEquals5_NEquals2()
        {
            // Arrange
            double x = 5.0;
            int n = 2;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(25.0, result, 0.0001);
        }

        [TestMethod]
        public void Power_PositiveExponent_NEquals1_ReturnsX()
        {
            // Arrange
            double x = 7.5;
            int n = 1;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(7.5, result, 0.0001);
        }

        // Test case: n < 0 (số mũ âm)
        [TestMethod]
        public void Power_NegativeExponent_ReturnsCorrectValue()
        {
            // Arrange
            double x = 2.0;
            int n = -2;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(0.25, result, 0.0001); // 2^(-2) = 1/4 = 0.25
        }

        [TestMethod]
        public void Power_NegativeExponent_XEquals5_NMinus1()
        {
            // Arrange
            double x = 5.0;
            int n = -1;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(0.2, result, 0.0001); // 5^(-1) = 1/5 = 0.2
        }

        [TestMethod]
        public void Power_NegativeExponent_XEquals3_NMinus3()
        {
            // Arrange
            double x = 3.0;
            int n = -3;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(1.0 / 27.0, result, 0.0001); // 3^(-3) = 1/27
        }

        // Test case: x âm
        [TestMethod]
        public void Power_NegativeBase_EvenExponent_ReturnsPositive()
        {
            // Arrange
            double x = -2.0;
            int n = 2;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(4.0, result, 0.0001);
        }

        [TestMethod]
        public void Power_NegativeBase_OddExponent_ReturnsNegative()
        {
            // Arrange
            double x = -2.0;
            int n = 3;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(-8.0, result, 0.0001);
        }

        // Test case: x = 1
        [TestMethod]
        public void Power_XEqualsOne_AnyExponent_ReturnsOne()
        {
            // Arrange
            double x = 1.0;
            int n = 100;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(1.0, result, 0.0001);
        }

        // Test case: số thực
        [TestMethod]
        public void Power_DecimalBase_PositiveExponent()
        {
            // Arrange
            double x = 1.5;
            int n = 2;

            // Act
            double result = PowerCalculator.Power(x, n);

            // Assert
            Assert.AreEqual(2.25, result, 0.0001); // 1.5^2 = 2.25
        }
    }
}
