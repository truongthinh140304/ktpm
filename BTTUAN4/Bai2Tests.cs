using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace BTTUAN4
{
    // Class Polynomial tính giá trị đa thức
    public class Polynomial
    {
        private int n;
        private List<int> a;

        public Polynomial(int n, List<int> a)
        {
            if (a.Count != n + 1)
                throw new ArgumentException("Invalid Data");

            this.n = n;
            this.a = a;
        }

        public int Cal(double x)
        {
            int result = 0;
            for (int i = 0; i <= this.n; i++)
            {
                result += (int)(a[i] * Math.Pow(x, i));
            }
            return result;
        }
    }

    [TestClass]
    public class Bai2Tests
    {
        // Test case: Constructor hợp lệ
        [TestMethod]
        public void Constructor_ValidInput_CreatesPolynomial()
        {
            // Arrange
            int n = 2;
            List<int> a = new List<int> { 1, 2, 3 }; // 1 + 2x + 3x^2

            // Act
            Polynomial poly = new Polynomial(n, a);

            // Assert - không ném exception nghĩa là thành công
            Assert.IsNotNull(poly);
        }

        // Test case: n âm - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_NegativeN_ThrowsArgumentException()
        {
            // Arrange
            int n = -1;
            List<int> a = new List<int> { 1, 2 };

            // Act
            Polynomial poly = new Polynomial(n, a);
        }

        // Test case: Số hệ số không đủ n+1 - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_NotEnoughCoefficients_ThrowsArgumentException()
        {
            // Arrange
            int n = 3;
            List<int> a = new List<int> { 1, 2 }; // Chỉ có 2 hệ số, cần 4

            // Act
            Polynomial poly = new Polynomial(n, a);
        }

        // Test case: Số hệ số dư - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_TooManyCoefficients_ThrowsArgumentException()
        {
            // Arrange
            int n = 1;
            List<int> a = new List<int> { 1, 2, 3, 4 }; // Có 4 hệ số, chỉ cần 2

            // Act
            Polynomial poly = new Polynomial(n, a);
        }

        // Test case: Kiểm tra message exception
        [TestMethod]
        public void Constructor_InvalidData_ExceptionMessageIsCorrect()
        {
            // Arrange
            int n = 2;
            List<int> a = new List<int> { 1 }; // Không đủ hệ số

            // Act & Assert
            try
            {
                Polynomial poly = new Polynomial(n, a);
                Assert.Fail("Expected ArgumentException was not thrown");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("Invalid Data", ex.Message);
            }
        }

        // Test case: Tính giá trị đa thức bậc 0
        [TestMethod]
        public void Cal_Degree0_ReturnsConstant()
        {
            // Arrange
            int n = 0;
            List<int> a = new List<int> { 5 }; // P(x) = 5
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(10);

            // Assert
            Assert.AreEqual(5, result);
        }

        // Test case: Tính giá trị đa thức bậc 1
        [TestMethod]
        public void Cal_Degree1_ReturnsCorrectValue()
        {
            // Arrange
            int n = 1;
            List<int> a = new List<int> { 2, 3 }; // P(x) = 2 + 3x
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(4); // P(4) = 2 + 3*4 = 14

            // Assert
            Assert.AreEqual(14, result);
        }

        // Test case: Tính giá trị đa thức bậc 2
        [TestMethod]
        public void Cal_Degree2_ReturnsCorrectValue()
        {
            // Arrange
            int n = 2;
            List<int> a = new List<int> { 1, 2, 1 }; // P(x) = 1 + 2x + x^2
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(3); // P(3) = 1 + 2*3 + 3^2 = 1 + 6 + 9 = 16

            // Assert
            Assert.AreEqual(16, result);
        }

        // Test case: x = 0
        [TestMethod]
        public void Cal_XEqualsZero_ReturnsA0()
        {
            // Arrange
            int n = 3;
            List<int> a = new List<int> { 7, 5, 3, 1 }; // P(x) = 7 + 5x + 3x^2 + x^3
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(0); // P(0) = 7

            // Assert
            Assert.AreEqual(7, result);
        }

        // Test case: x = 1
        [TestMethod]
        public void Cal_XEqualsOne_ReturnsSumOfCoefficients()
        {
            // Arrange
            int n = 2;
            List<int> a = new List<int> { 1, 2, 3 }; // P(x) = 1 + 2x + 3x^2
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(1); // P(1) = 1 + 2 + 3 = 6

            // Assert
            Assert.AreEqual(6, result);
        }

        // Test case: x âm
        [TestMethod]
        public void Cal_NegativeX_ReturnsCorrectValue()
        {
            // Arrange
            int n = 2;
            List<int> a = new List<int> { 1, 2, 1 }; // P(x) = 1 + 2x + x^2
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(-2); // P(-2) = 1 + 2*(-2) + (-2)^2 = 1 - 4 + 4 = 1

            // Assert
            Assert.AreEqual(1, result);
        }

        // Test case: Hệ số âm
        [TestMethod]
        public void Cal_NegativeCoefficients_ReturnsCorrectValue()
        {
            // Arrange
            int n = 2;
            List<int> a = new List<int> { -1, -2, 3 }; // P(x) = -1 - 2x + 3x^2
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(2); // P(2) = -1 - 2*2 + 3*4 = -1 - 4 + 12 = 7

            // Assert
            Assert.AreEqual(7, result);
        }

        // Test case: Đa thức bậc cao hơn
        [TestMethod]
        public void Cal_Degree3_ReturnsCorrectValue()
        {
            // Arrange
            int n = 3;
            List<int> a = new List<int> { 1, 1, 1, 1 }; // P(x) = 1 + x + x^2 + x^3
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(2); // P(2) = 1 + 2 + 4 + 8 = 15

            // Assert
            Assert.AreEqual(15, result);
        }

        // Test case: x là số thực
        [TestMethod]
        public void Cal_DecimalX_ReturnsIntegerResult()
        {
            // Arrange
            int n = 1;
            List<int> a = new List<int> { 0, 2 }; // P(x) = 2x
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(2.5); // P(2.5) = 2 * 2.5 = 5

            // Assert
            Assert.AreEqual(5, result);
        }

        // Test case: Tất cả hệ số bằng 0
        [TestMethod]
        public void Cal_AllZeroCoefficients_ReturnsZero()
        {
            // Arrange
            int n = 2;
            List<int> a = new List<int> { 0, 0, 0 }; // P(x) = 0
            Polynomial poly = new Polynomial(n, a);

            // Act
            int result = poly.Cal(100);

            // Assert
            Assert.AreEqual(0, result);
        }
    }
}
