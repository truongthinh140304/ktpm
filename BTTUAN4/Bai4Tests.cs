using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace BTTUAN4
{
    // Class Diem - Điểm trong không gian hai chiều
    public class Diem
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Diem(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    // Class HinhChuNhat - Hình chữ nhật xác định bởi 2 điểm
    public class HinhChuNhat
    {
        public Diem DiemTrenBenTrai { get; set; }  // Điểm trên bên trái
        public Diem DiemDuoiBenPhai { get; set; }  // Điểm dưới bên phải

        public HinhChuNhat(Diem diemTrenBenTrai, Diem diemDuoiBenPhai)
        {
            if (diemTrenBenTrai == null || diemDuoiBenPhai == null)
                throw new ArgumentException("Invalid Points");

            // Kiểm tra điểm trên bên trái phải có x < x của điểm dưới bên phải
            // và y > y của điểm dưới bên phải
            if (diemTrenBenTrai.X >= diemDuoiBenPhai.X || diemTrenBenTrai.Y <= diemDuoiBenPhai.Y)
                throw new ArgumentException("Invalid Rectangle");

            DiemTrenBenTrai = diemTrenBenTrai;
            DiemDuoiBenPhai = diemDuoiBenPhai;
        }

        // Tính diện tích hình chữ nhật
        public double TinhDienTich()
        {
            double chieuRong = DiemDuoiBenPhai.X - DiemTrenBenTrai.X;
            double chieuCao = DiemTrenBenTrai.Y - DiemDuoiBenPhai.Y;
            return chieuRong * chieuCao;
        }

        // Kiểm tra hai hình chữ nhật có giao nhau hay không
        public bool KiemTraGiaoNhau(HinhChuNhat other)
        {
            if (other == null)
                throw new ArgumentException("Invalid Rectangle");

            // Hai hình chữ nhật KHÔNG giao nhau nếu:
            // - Một hình nằm hoàn toàn bên trái hình kia
            // - Một hình nằm hoàn toàn bên phải hình kia
            // - Một hình nằm hoàn toàn phía trên hình kia
            // - Một hình nằm hoàn toàn phía dưới hình kia

            // Hình this nằm bên trái hình other
            if (this.DiemDuoiBenPhai.X <= other.DiemTrenBenTrai.X)
                return false;

            // Hình this nằm bên phải hình other
            if (this.DiemTrenBenTrai.X >= other.DiemDuoiBenPhai.X)
                return false;

            // Hình this nằm phía trên hình other
            if (this.DiemDuoiBenPhai.Y >= other.DiemTrenBenTrai.Y)
                return false;

            // Hình this nằm phía dưới hình other
            if (this.DiemTrenBenTrai.Y <= other.DiemDuoiBenPhai.Y)
                return false;

            return true;
        }
    }

    [TestClass]
    public class Bai4Tests
    {
        #region Diem Tests

        [TestMethod]
        public void Diem_Constructor_CreatesPoint()
        {
            // Arrange & Act
            Diem diem = new Diem(3, 5);

            // Assert
            Assert.AreEqual(3, diem.X);
            Assert.AreEqual(5, diem.Y);
        }

        [TestMethod]
        public void Diem_NegativeCoordinates_CreatesPoint()
        {
            // Arrange & Act
            Diem diem = new Diem(-3, -5);

            // Assert
            Assert.AreEqual(-3, diem.X);
            Assert.AreEqual(-5, diem.Y);
        }

        [TestMethod]
        public void Diem_ZeroCoordinates_CreatesPoint()
        {
            // Arrange & Act
            Diem diem = new Diem(0, 0);

            // Assert
            Assert.AreEqual(0, diem.X);
            Assert.AreEqual(0, diem.Y);
        }

        #endregion

        #region HinhChuNhat Constructor Tests

        [TestMethod]
        public void HinhChuNhat_ValidPoints_CreatesRectangle()
        {
            // Arrange
            Diem topLeft = new Diem(0, 10);
            Diem bottomRight = new Diem(5, 0);

            // Act
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);

            // Assert
            Assert.IsNotNull(hcn);
            Assert.AreEqual(0, hcn.DiemTrenBenTrai.X);
            Assert.AreEqual(10, hcn.DiemTrenBenTrai.Y);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HinhChuNhat_NullTopLeft_ThrowsArgumentException()
        {
            // Arrange
            Diem bottomRight = new Diem(5, 0);

            // Act
            HinhChuNhat hcn = new HinhChuNhat(null, bottomRight);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HinhChuNhat_NullBottomRight_ThrowsArgumentException()
        {
            // Arrange
            Diem topLeft = new Diem(0, 10);

            // Act
            HinhChuNhat hcn = new HinhChuNhat(topLeft, null);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HinhChuNhat_InvalidPoints_TopLeftXGreaterThanBottomRightX_ThrowsException()
        {
            // Arrange - X của điểm trên bên trái > X của điểm dưới bên phải
            Diem topLeft = new Diem(10, 10);
            Diem bottomRight = new Diem(5, 0);

            // Act
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HinhChuNhat_InvalidPoints_TopLeftYLessThanBottomRightY_ThrowsException()
        {
            // Arrange - Y của điểm trên bên trái < Y của điểm dưới bên phải
            Diem topLeft = new Diem(0, 0);
            Diem bottomRight = new Diem(5, 10);

            // Act
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HinhChuNhat_SameXCoordinates_ThrowsException()
        {
            // Arrange - Cùng tọa độ X (không tạo thành hình chữ nhật)
            Diem topLeft = new Diem(5, 10);
            Diem bottomRight = new Diem(5, 0);

            // Act
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HinhChuNhat_SameYCoordinates_ThrowsException()
        {
            // Arrange - Cùng tọa độ Y (không tạo thành hình chữ nhật)
            Diem topLeft = new Diem(0, 5);
            Diem bottomRight = new Diem(10, 5);

            // Act
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);
        }

        #endregion

        #region TinhDienTich Tests

        [TestMethod]
        public void TinhDienTich_ValidRectangle_ReturnsCorrectArea()
        {
            // Arrange - Hình chữ nhật 5x10
            Diem topLeft = new Diem(0, 10);
            Diem bottomRight = new Diem(5, 0);
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);

            // Act
            double area = hcn.TinhDienTich();

            // Assert
            Assert.AreEqual(50, area, 0.0001);
        }

        [TestMethod]
        public void TinhDienTich_Square_ReturnsCorrectArea()
        {
            // Arrange - Hình vuông 4x4
            Diem topLeft = new Diem(1, 5);
            Diem bottomRight = new Diem(5, 1);
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);

            // Act
            double area = hcn.TinhDienTich();

            // Assert
            Assert.AreEqual(16, area, 0.0001);
        }

        [TestMethod]
        public void TinhDienTich_SmallRectangle_ReturnsCorrectArea()
        {
            // Arrange - Hình chữ nhật 1x1
            Diem topLeft = new Diem(0, 1);
            Diem bottomRight = new Diem(1, 0);
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);

            // Act
            double area = hcn.TinhDienTich();

            // Assert
            Assert.AreEqual(1, area, 0.0001);
        }

        [TestMethod]
        public void TinhDienTich_NegativeCoordinates_ReturnsCorrectArea()
        {
            // Arrange - Hình chữ nhật với tọa độ âm
            Diem topLeft = new Diem(-5, 5);
            Diem bottomRight = new Diem(5, -5);
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);

            // Act
            double area = hcn.TinhDienTich();

            // Assert
            Assert.AreEqual(100, area, 0.0001); // 10 x 10 = 100
        }

        [TestMethod]
        public void TinhDienTich_DecimalCoordinates_ReturnsCorrectArea()
        {
            // Arrange
            Diem topLeft = new Diem(0.5, 3.5);
            Diem bottomRight = new Diem(2.5, 1.5);
            HinhChuNhat hcn = new HinhChuNhat(topLeft, bottomRight);

            // Act
            double area = hcn.TinhDienTich();

            // Assert
            Assert.AreEqual(4, area, 0.0001); // 2 x 2 = 4
        }

        #endregion

        #region KiemTraGiaoNhau Tests

        [TestMethod]
        public void KiemTraGiaoNhau_OverlappingRectangles_ReturnsTrue()
        {
            // Arrange - Hai hình chữ nhật giao nhau
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(5, 15), new Diem(15, 5));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_OneInsideAnother_ReturnsTrue()
        {
            // Arrange - Hình nhỏ nằm trong hình lớn
            HinhChuNhat hcnLon = new HinhChuNhat(new Diem(0, 20), new Diem(20, 0));
            HinhChuNhat hcnNho = new HinhChuNhat(new Diem(5, 15), new Diem(15, 5));

            // Act
            bool result = hcnLon.KiemTraGiaoNhau(hcnNho);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_SameRectangle_ReturnsTrue()
        {
            // Arrange - Hai hình chữ nhật giống hệt nhau
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_LeftOfOther_ReturnsFalse()
        {
            // Arrange - Hình 1 nằm hoàn toàn bên trái hình 2
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 10), new Diem(5, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(10, 10), new Diem(20, 0));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_RightOfOther_ReturnsFalse()
        {
            // Arrange - Hình 1 nằm hoàn toàn bên phải hình 2
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(15, 10), new Diem(25, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_AboveOther_ReturnsFalse()
        {
            // Arrange - Hình 1 nằm hoàn toàn phía trên hình 2
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 30), new Diem(10, 20));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_BelowOther_ReturnsFalse()
        {
            // Arrange - Hình 1 nằm hoàn toàn phía dưới hình 2
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, -5), new Diem(10, -15));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_TouchingEdges_ReturnsFalse()
        {
            // Arrange - Hai hình chữ nhật chạm cạnh nhau (không giao nhau)
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(10, 10), new Diem(20, 0));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsFalse(result); // Chạm cạnh không tính là giao nhau
        }

        [TestMethod]
        public void KiemTraGiaoNhau_TouchingCorner_ReturnsFalse()
        {
            // Arrange - Hai hình chữ nhật chạm góc
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(10, 20), new Diem(20, 10));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void KiemTraGiaoNhau_NullOther_ThrowsArgumentException()
        {
            // Arrange
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 10), new Diem(10, 0));

            // Act
            hcn1.KiemTraGiaoNhau(null);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_PartialOverlapHorizontal_ReturnsTrue()
        {
            // Arrange - Giao nhau một phần theo chiều ngang
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 10), new Diem(15, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(10, 10), new Diem(25, 0));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void KiemTraGiaoNhau_PartialOverlapVertical_ReturnsTrue()
        {
            // Arrange - Giao nhau một phần theo chiều dọc
            HinhChuNhat hcn1 = new HinhChuNhat(new Diem(0, 15), new Diem(10, 0));
            HinhChuNhat hcn2 = new HinhChuNhat(new Diem(0, 10), new Diem(10, -5));

            // Act
            bool result = hcn1.KiemTraGiaoNhau(hcn2);

            // Assert
            Assert.IsTrue(result);
        }

        #endregion
    }
}
