using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BTTUAN4
{
    // Class HocVien - Thông tin học viên
    public class HocVien
    {
        public string MaSo { get; set; }        // Mã số học viên
        public string HoTen { get; set; }       // Họ tên
        public string QueQuan { get; set; }     // Quê quán
        public double DiemMon1 { get; set; }    // Điểm môn học chính 1
        public double DiemMon2 { get; set; }    // Điểm môn học chính 2
        public double DiemMon3 { get; set; }    // Điểm môn học chính 3

        public HocVien(string maSo, string hoTen, string queQuan, double diemMon1, double diemMon2, double diemMon3)
        {
            if (string.IsNullOrEmpty(maSo) || string.IsNullOrEmpty(hoTen))
                throw new ArgumentException("Invalid Data");

            if (diemMon1 < 0 || diemMon1 > 10 || diemMon2 < 0 || diemMon2 > 10 || diemMon3 < 0 || diemMon3 > 10)
                throw new ArgumentException("Invalid Score");

            MaSo = maSo;
            HoTen = hoTen;
            QueQuan = queQuan;
            DiemMon1 = diemMon1;
            DiemMon2 = diemMon2;
            DiemMon3 = diemMon3;
        }

        // Tính điểm trung bình
        public double TinhDiemTrungBinh()
        {
            return (DiemMon1 + DiemMon2 + DiemMon3) / 3.0;
        }

        // Kiểm tra có môn nào dưới 5 không
        public bool CoMonDuoi5()
        {
            return DiemMon1 < 5 || DiemMon2 < 5 || DiemMon3 < 5;
        }
    }

    // Class QuanLyHocVien - Quản lý danh sách học viên
    public class QuanLyHocVien
    {
        private List<HocVien> danhSachHocVien;

        public QuanLyHocVien()
        {
            danhSachHocVien = new List<HocVien>();
        }

        // Thêm học viên vào danh sách
        public void ThemHocVien(HocVien hv)
        {
            if (hv == null)
                throw new ArgumentException("Invalid Student");

            // Kiểm tra mã số trùng
            if (danhSachHocVien.Any(h => h.MaSo == hv.MaSo))
                throw new ArgumentException("Duplicate ID");

            danhSachHocVien.Add(hv);
        }

        // Lấy số lượng học viên
        public int SoLuongHocVien()
        {
            return danhSachHocVien.Count;
        }

        // Kiểm tra học viên có đủ điều kiện nhận học bổng hay không
        // Điều kiện: Điểm trung bình >= 8.0 VÀ không có môn nào dưới 5
        public bool DuDieuKienHocBong(HocVien hv)
        {
            if (hv == null)
                throw new ArgumentException("Invalid Student");

            return hv.TinhDiemTrungBinh() >= 8.0 && !hv.CoMonDuoi5();
        }

        // Lấy danh sách học viên đủ điều kiện nhận học bổng
        public List<HocVien> LayDanhSachHocBong()
        {
            return danhSachHocVien.Where(hv => DuDieuKienHocBong(hv)).ToList();
        }
    }

    [TestClass]
    public class Bai5Tests
    {
        #region HocVien Constructor Tests

        [TestMethod]
        public void HocVien_ValidData_CreatesStudent()
        {
            // Arrange & Act
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.5);

            // Assert
            Assert.IsNotNull(hv);
            Assert.AreEqual("HV001", hv.MaSo);
            Assert.AreEqual("Nguyen Van A", hv.HoTen);
            Assert.AreEqual("Ha Noi", hv.QueQuan);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HocVien_EmptyMaSo_ThrowsArgumentException()
        {
            // Arrange & Act
            HocVien hv = new HocVien("", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HocVien_NullMaSo_ThrowsArgumentException()
        {
            // Arrange & Act
            HocVien hv = new HocVien(null, "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HocVien_EmptyHoTen_ThrowsArgumentException()
        {
            // Arrange & Act
            HocVien hv = new HocVien("HV001", "", "Ha Noi", 8.0, 9.0, 7.5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HocVien_NullHoTen_ThrowsArgumentException()
        {
            // Arrange & Act
            HocVien hv = new HocVien("HV001", null, "Ha Noi", 8.0, 9.0, 7.5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HocVien_NegativeScore_ThrowsArgumentException()
        {
            // Arrange & Act
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", -1, 9.0, 7.5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void HocVien_ScoreGreaterThan10_ThrowsArgumentException()
        {
            // Arrange & Act
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 11.0, 7.5);
        }

        [TestMethod]
        public void HocVien_BoundaryScores_CreatesStudent()
        {
            // Arrange & Act - Điểm biên 0 và 10
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 0, 10, 5);

            // Assert
            Assert.IsNotNull(hv);
        }

        #endregion

        #region TinhDiemTrungBinh Tests

        [TestMethod]
        public void TinhDiemTrungBinh_ValidScores_ReturnsCorrectAverage()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.0);

            // Act
            double dtb = hv.TinhDiemTrungBinh();

            // Assert
            Assert.AreEqual(8.0, dtb, 0.0001);
        }

        [TestMethod]
        public void TinhDiemTrungBinh_AllSameScores_ReturnsScore()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 7.5, 7.5, 7.5);

            // Act
            double dtb = hv.TinhDiemTrungBinh();

            // Assert
            Assert.AreEqual(7.5, dtb, 0.0001);
        }

        [TestMethod]
        public void TinhDiemTrungBinh_MaxScores_Returns10()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 10, 10, 10);

            // Act
            double dtb = hv.TinhDiemTrungBinh();

            // Assert
            Assert.AreEqual(10.0, dtb, 0.0001);
        }

        [TestMethod]
        public void TinhDiemTrungBinh_MinScores_Returns0()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 0, 0, 0);

            // Act
            double dtb = hv.TinhDiemTrungBinh();

            // Assert
            Assert.AreEqual(0.0, dtb, 0.0001);
        }

        #endregion

        #region CoMonDuoi5 Tests

        [TestMethod]
        public void CoMonDuoi5_AllAbove5_ReturnsFalse()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.0);

            // Act
            bool result = hv.CoMonDuoi5();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CoMonDuoi5_FirstSubjectBelow5_ReturnsTrue()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 4.0, 9.0, 7.0);

            // Act
            bool result = hv.CoMonDuoi5();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CoMonDuoi5_SecondSubjectBelow5_ReturnsTrue()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 4.5, 7.0);

            // Act
            bool result = hv.CoMonDuoi5();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CoMonDuoi5_ThirdSubjectBelow5_ReturnsTrue()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 3.0);

            // Act
            bool result = hv.CoMonDuoi5();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CoMonDuoi5_ExactlyAt5_ReturnsFalse()
        {
            // Arrange - Điểm đúng bằng 5 không tính là dưới 5
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 5.0, 5.0, 5.0);

            // Act
            bool result = hv.CoMonDuoi5();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CoMonDuoi5_JustBelow5_ReturnsTrue()
        {
            // Arrange
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 4.9, 9.0, 7.0);

            // Act
            bool result = hv.CoMonDuoi5();

            // Assert
            Assert.IsTrue(result);
        }

        #endregion

        #region QuanLyHocVien Tests

        [TestMethod]
        public void ThemHocVien_ValidStudent_AddsToList()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.0);

            // Act
            ql.ThemHocVien(hv);

            // Assert
            Assert.AreEqual(1, ql.SoLuongHocVien());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ThemHocVien_NullStudent_ThrowsArgumentException()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();

            // Act
            ql.ThemHocVien(null);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ThemHocVien_DuplicateID_ThrowsArgumentException()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv1 = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.0);
            HocVien hv2 = new HocVien("HV001", "Tran Van B", "HCM", 7.0, 8.0, 9.0);

            // Act
            ql.ThemHocVien(hv1);
            ql.ThemHocVien(hv2); // Trùng mã số
        }

        [TestMethod]
        public void ThemHocVien_MultipleStudents_AddsAll()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv1 = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 7.0);
            HocVien hv2 = new HocVien("HV002", "Tran Van B", "HCM", 7.0, 8.0, 9.0);
            HocVien hv3 = new HocVien("HV003", "Le Van C", "Da Nang", 6.0, 7.0, 8.0);

            // Act
            ql.ThemHocVien(hv1);
            ql.ThemHocVien(hv2);
            ql.ThemHocVien(hv3);

            // Assert
            Assert.AreEqual(3, ql.SoLuongHocVien());
        }

        #endregion

        #region DuDieuKienHocBong Tests

        [TestMethod]
        public void DuDieuKienHocBong_AverageAbove8AndNoSubjectBelow5_ReturnsTrue()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 8.0);
            // DTB = 8.33, không có môn dưới 5

            // Act
            bool result = ql.DuDieuKienHocBong(hv);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void DuDieuKienHocBong_AverageExactly8AndNoSubjectBelow5_ReturnsTrue()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 8.0, 8.0);
            // DTB = 8.0, không có môn dưới 5

            // Act
            bool result = ql.DuDieuKienHocBong(hv);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void DuDieuKienHocBong_AverageBelow8_ReturnsFalse()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 7.0, 7.0, 7.0);
            // DTB = 7.0 < 8.0

            // Act
            bool result = ql.DuDieuKienHocBong(hv);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void DuDieuKienHocBong_AverageAbove8ButHasSubjectBelow5_ReturnsFalse()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 10.0, 10.0, 4.0);
            // DTB = 8.0, nhưng có môn dưới 5

            // Act
            bool result = ql.DuDieuKienHocBong(hv);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void DuDieuKienHocBong_AverageJustBelow8_ReturnsFalse()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            HocVien hv = new HocVien("HV001", "Nguyen Van A", "Ha Noi", 7.9, 7.9, 7.9);
            // DTB = 7.9 < 8.0

            // Act
            bool result = ql.DuDieuKienHocBong(hv);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void DuDieuKienHocBong_NullStudent_ThrowsArgumentException()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();

            // Act
            ql.DuDieuKienHocBong(null);
        }

        #endregion

        #region LayDanhSachHocBong Tests

        [TestMethod]
        public void LayDanhSachHocBong_EmptyList_ReturnsEmptyList()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();

            // Act
            List<HocVien> result = ql.LayDanhSachHocBong();

            // Assert
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void LayDanhSachHocBong_NoQualifiedStudents_ReturnsEmptyList()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            ql.ThemHocVien(new HocVien("HV001", "Nguyen Van A", "Ha Noi", 5.0, 6.0, 7.0)); // DTB = 6.0
            ql.ThemHocVien(new HocVien("HV002", "Tran Van B", "HCM", 6.0, 6.0, 6.0)); // DTB = 6.0

            // Act
            List<HocVien> result = ql.LayDanhSachHocBong();

            // Assert
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void LayDanhSachHocBong_AllQualified_ReturnsAllStudents()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            ql.ThemHocVien(new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 8.0));
            ql.ThemHocVien(new HocVien("HV002", "Tran Van B", "HCM", 9.0, 9.0, 9.0));

            // Act
            List<HocVien> result = ql.LayDanhSachHocBong();

            // Assert
            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void LayDanhSachHocBong_SomeQualified_ReturnsOnlyQualifiedStudents()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            ql.ThemHocVien(new HocVien("HV001", "Nguyen Van A", "Ha Noi", 8.0, 9.0, 8.0)); // Đủ điều kiện
            ql.ThemHocVien(new HocVien("HV002", "Tran Van B", "HCM", 6.0, 6.0, 6.0)); // Không đủ
            ql.ThemHocVien(new HocVien("HV003", "Le Van C", "Da Nang", 9.0, 9.0, 9.0)); // Đủ điều kiện
            ql.ThemHocVien(new HocVien("HV004", "Pham Van D", "Hue", 10.0, 10.0, 4.0)); // Có môn dưới 5

            // Act
            List<HocVien> result = ql.LayDanhSachHocBong();

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Any(hv => hv.MaSo == "HV001"));
            Assert.IsTrue(result.Any(hv => hv.MaSo == "HV003"));
        }

        [TestMethod]
        public void LayDanhSachHocBong_StudentWithHighAverageButSubjectBelow5_NotIncluded()
        {
            // Arrange
            QuanLyHocVien ql = new QuanLyHocVien();
            // DTB = 8.0 nhưng có môn 4.0 < 5
            ql.ThemHocVien(new HocVien("HV001", "Nguyen Van A", "Ha Noi", 10.0, 10.0, 4.0));

            // Act
            List<HocVien> result = ql.LayDanhSachHocBong();

            // Assert
            Assert.AreEqual(0, result.Count);
        }

        #endregion
    }
}
