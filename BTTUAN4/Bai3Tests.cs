using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace BTTUAN4
{
    // Class Radix chuyển đổi số nguyên dương cơ số 10 sang cơ số k (2 <= k <= 16)
    public class Radix
    {
        private int number;

        public Radix(int number)
        {
            if (number < 0)
                throw new ArgumentException("Incorrect Value");

            this.number = number;
        }

        public string ConvertDecimalToAnother(int radix = 2)
        {
            int n = this.number;

            if (radix < 2 || radix > 16)
                throw new ArgumentException("Invalid Radix");

            List<string> result = new List<string>();
            while (n > 0)
            {
                int value = n % radix;
                if (value < 10)
                    result.Add(value.ToString());
                else
                {
                    switch (value)
                    {
                        case 10: result.Add("A"); break;
                        case 11: result.Add("B"); break;
                        case 12: result.Add("C"); break;
                        case 13: result.Add("D"); break;
                        case 14: result.Add("E"); break;
                        case 15: result.Add("F"); break;
                    }
                }
                n /= radix;
            }

            result.Reverse();
            return String.Join("", result.ToArray());
        }
    }

    [TestClass]
    public class Bai3Tests
    {
        #region Constructor Tests

        // Test case: Constructor hợp lệ với số dương
        [TestMethod]
        public void Constructor_PositiveNumber_CreatesRadix()
        {
            // Arrange & Act
            Radix radix = new Radix(10);

            // Assert
            Assert.IsNotNull(radix);
        }

        // Test case: Constructor với số 0
        [TestMethod]
        public void Constructor_Zero_CreatesRadix()
        {
            // Arrange & Act
            Radix radix = new Radix(0);

            // Assert
            Assert.IsNotNull(radix);
        }

        // Test case: Constructor với số âm - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_NegativeNumber_ThrowsArgumentException()
        {
            // Arrange & Act
            Radix radix = new Radix(-1);
        }

        // Test case: Kiểm tra message exception cho số âm
        [TestMethod]
        public void Constructor_NegativeNumber_ExceptionMessageIsCorrect()
        {
            // Arrange & Act & Assert
            try
            {
                Radix radix = new Radix(-5);
                Assert.Fail("Expected ArgumentException was not thrown");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("Incorrect Value", ex.Message);
            }
        }

        #endregion

        #region ConvertDecimalToAnother - Invalid Radix Tests

        // Test case: radix < 2 - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Convert_RadixLessThan2_ThrowsArgumentException()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act
            radix.ConvertDecimalToAnother(1);
        }

        // Test case: radix = 0 - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Convert_RadixZero_ThrowsArgumentException()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act
            radix.ConvertDecimalToAnother(0);
        }

        // Test case: radix > 16 - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Convert_RadixGreaterThan16_ThrowsArgumentException()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act
            radix.ConvertDecimalToAnother(17);
        }

        // Test case: Kiểm tra message exception cho radix không hợp lệ
        [TestMethod]
        public void Convert_InvalidRadix_ExceptionMessageIsCorrect()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act & Assert
            try
            {
                radix.ConvertDecimalToAnother(20);
                Assert.Fail("Expected ArgumentException was not thrown");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("Invalid Radix", ex.Message);
            }
        }

        // Test case: radix âm - ném ArgumentException
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Convert_NegativeRadix_ThrowsArgumentException()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act
            radix.ConvertDecimalToAnother(-2);
        }

        #endregion

        #region ConvertDecimalToAnother - Binary (radix = 2) Tests

        // Test case: Chuyển sang nhị phân (default radix = 2)
        [TestMethod]
        public void Convert_ToBinary_DefaultRadix()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act
            string result = radix.ConvertDecimalToAnother(); // default radix = 2

            // Assert
            Assert.AreEqual("1010", result); // 10 = 1010 (binary)
        }

        [TestMethod]
        public void Convert_ToBinary_Number8()
        {
            // Arrange
            Radix radix = new Radix(8);

            // Act
            string result = radix.ConvertDecimalToAnother(2);

            // Assert
            Assert.AreEqual("1000", result); // 8 = 1000 (binary)
        }

        [TestMethod]
        public void Convert_ToBinary_Number1()
        {
            // Arrange
            Radix radix = new Radix(1);

            // Act
            string result = radix.ConvertDecimalToAnother(2);

            // Assert
            Assert.AreEqual("1", result);
        }

        [TestMethod]
        public void Convert_ToBinary_Number255()
        {
            // Arrange
            Radix radix = new Radix(255);

            // Act
            string result = radix.ConvertDecimalToAnother(2);

            // Assert
            Assert.AreEqual("11111111", result); // 255 = 11111111 (binary)
        }

        #endregion

        #region ConvertDecimalToAnother - Octal (radix = 8) Tests

        [TestMethod]
        public void Convert_ToOctal_Number64()
        {
            // Arrange
            Radix radix = new Radix(64);

            // Act
            string result = radix.ConvertDecimalToAnother(8);

            // Assert
            Assert.AreEqual("100", result); // 64 = 100 (octal)
        }

        [TestMethod]
        public void Convert_ToOctal_Number83()
        {
            // Arrange
            Radix radix = new Radix(83);

            // Act
            string result = radix.ConvertDecimalToAnother(8);

            // Assert
            Assert.AreEqual("123", result); // 83 = 123 (octal)
        }

        #endregion

        #region ConvertDecimalToAnother - Decimal (radix = 10) Tests

        [TestMethod]
        public void Convert_ToDecimal_ReturnsSameNumber()
        {
            // Arrange
            Radix radix = new Radix(123);

            // Act
            string result = radix.ConvertDecimalToAnother(10);

            // Assert
            Assert.AreEqual("123", result);
        }

        [TestMethod]
        public void Convert_ToDecimal_Number9()
        {
            // Arrange
            Radix radix = new Radix(9);

            // Act
            string result = radix.ConvertDecimalToAnother(10);

            // Assert
            Assert.AreEqual("9", result);
        }

        #endregion

        #region ConvertDecimalToAnother - Hexadecimal (radix = 16) Tests

        [TestMethod]
        public void Convert_ToHex_Number255()
        {
            // Arrange
            Radix radix = new Radix(255);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("FF", result); // 255 = FF (hex)
        }

        [TestMethod]
        public void Convert_ToHex_Number16()
        {
            // Arrange
            Radix radix = new Radix(16);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("10", result); // 16 = 10 (hex)
        }

        [TestMethod]
        public void Convert_ToHex_Number10()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("A", result); // 10 = A (hex)
        }

        [TestMethod]
        public void Convert_ToHex_Number11()
        {
            // Arrange
            Radix radix = new Radix(11);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("B", result); // 11 = B (hex)
        }

        [TestMethod]
        public void Convert_ToHex_Number15()
        {
            // Arrange
            Radix radix = new Radix(15);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("F", result); // 15 = F (hex)
        }

        [TestMethod]
        public void Convert_ToHex_Number2748()
        {
            // Arrange
            Radix radix = new Radix(2748);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("ABC", result); // 2748 = ABC (hex)
        }

        [TestMethod]
        public void Convert_ToHex_Number256()
        {
            // Arrange
            Radix radix = new Radix(256);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("100", result); // 256 = 100 (hex)
        }

        #endregion

        #region ConvertDecimalToAnother - Other Radix Tests

        // Test case: radix = 3
        [TestMethod]
        public void Convert_ToBase3_Number10()
        {
            // Arrange
            Radix radix = new Radix(10);

            // Act
            string result = radix.ConvertDecimalToAnother(3);

            // Assert
            Assert.AreEqual("101", result); // 10 = 101 (base 3)
        }

        // Test case: radix = 5
        [TestMethod]
        public void Convert_ToBase5_Number25()
        {
            // Arrange
            Radix radix = new Radix(25);

            // Act
            string result = radix.ConvertDecimalToAnother(5);

            // Assert
            Assert.AreEqual("100", result); // 25 = 100 (base 5)
        }

        #endregion

        #region ConvertDecimalToAnother - Edge Cases

        // Test case: number = 0
        [TestMethod]
        public void Convert_Zero_ReturnsEmptyString()
        {
            // Arrange
            Radix radix = new Radix(0);

            // Act
            string result = radix.ConvertDecimalToAnother(2);

            // Assert
            Assert.AreEqual("", result); // 0 trả về chuỗi rỗng theo logic hiện tại
        }

        // Test case: Boundary radix = 2 (min valid)
        [TestMethod]
        public void Convert_RadixEquals2_ValidBoundary()
        {
            // Arrange
            Radix radix = new Radix(5);

            // Act
            string result = radix.ConvertDecimalToAnother(2);

            // Assert
            Assert.AreEqual("101", result); // 5 = 101 (binary)
        }

        // Test case: Boundary radix = 16 (max valid)
        [TestMethod]
        public void Convert_RadixEquals16_ValidBoundary()
        {
            // Arrange
            Radix radix = new Radix(31);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("1F", result); // 31 = 1F (hex)
        }

        // Test case: Large number
        [TestMethod]
        public void Convert_LargeNumber_ToBinary()
        {
            // Arrange
            Radix radix = new Radix(1024);

            // Act
            string result = radix.ConvertDecimalToAnother(2);

            // Assert
            Assert.AreEqual("10000000000", result); // 1024 = 2^10
        }

        // Test case: Large number to hex
        [TestMethod]
        public void Convert_LargeNumber_ToHex()
        {
            // Arrange
            Radix radix = new Radix(65535);

            // Act
            string result = radix.ConvertDecimalToAnother(16);

            // Assert
            Assert.AreEqual("FFFF", result); // 65535 = FFFF (hex)
        }

        #endregion
    }
}
