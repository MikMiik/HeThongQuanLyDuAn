using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Repositories;

namespace HeThongQuanLyDuAn.Tests;

public static class PhanHe1Tests
{
    public static void RunAll(TestRunner runner)
    {
        runner.Run("UT-01", "DuAn_Validate_NgayKetThucNhoHonNgayBatDau_NemDuAnKhongHopLe", () =>
        {
            var da = new DuAn
            {
                Id = "DA01", TenDuAn = "Đường Vành Đai", MaChuDauTu = "CDT01", MaPhong = "PB01",
                NgayBatDau = new DateTime(2026, 6, 1), NgayKetThuc = new DateTime(2026, 5, 1),
                TongVonDuToan = 1_000_000m, TrangThai = TrangThaiDuAn.DeXuat
            };
            TestRunner.AssertThrows<DuAnKhongHopLeException>(() => da.Validate());
        });

        runner.Run("UT-02", "DuAn_Validate_TongVonBangKhong_NemDuAnKhongHopLe", () =>
        {
            var da = new DuAn
            {
                Id = "DA01", TenDuAn = "Cầu Nhật Tân", MaChuDauTu = "CDT01", MaPhong = "PB01",
                NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31),
                TongVonDuToan = 0m, TrangThai = TrangThaiDuAn.DeXuat
            };
            TestRunner.AssertThrows<DuAnKhongHopLeException>(() => da.Validate());
        });

        runner.Run("UT-03", "DuAn_Validate_ThieuMaChuDauTu_NemDuAnKhongHopLe", () =>
        {
            var da = new DuAn
            {
                Id = "DA01", TenDuAn = "Cầu Nhật Tân", MaChuDauTu = "   ", MaPhong = "PB01",
                NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31),
                TongVonDuToan = 500_000m, TrangThai = TrangThaiDuAn.DeXuat
            };
            TestRunner.AssertThrows<DuAnKhongHopLeException>(() => da.Validate());
        });

        runner.Run("UT-04", "DuAn_Validate_ThieuMaPhong_NemDuAnKhongHopLe", () =>
        {
            var da = new DuAn
            {
                Id = "DA01", TenDuAn = "Cầu Nhật Tân", MaChuDauTu = "CDT01", MaPhong = "",
                NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31),
                TongVonDuToan = 500_000m, TrangThai = TrangThaiDuAn.DeXuat
            };
            TestRunner.AssertThrows<DuAnKhongHopLeException>(() => da.Validate());
        });

        runner.Run("UT-05", "HopDong_Validate_NgayHetHanTruocNgayKy_NemHopDongHetHan", () =>
        {
            var hd = new HopDong
            {
                Id = "HD01", MaDuAn = "DA01", MaNhaThau = "NT01", TenHopDong = "Gói thầu số 1",
                GiaTriHopDong = 500_000m,
                NgayKy = new DateTime(2026, 5, 10), NgayHetHan = new DateTime(2026, 5, 1)
            };
            TestRunner.AssertThrows<HopDongHetHanException>(() => hd.Validate());
        });

        runner.Run("UT-06", "HopDong_Validate_GiaTriAm_NemDomainValidation", () =>
        {
            var hd = new HopDong
            {
                Id = "HD01", MaDuAn = "DA01", MaNhaThau = "NT01", TenHopDong = "Gói thầu số 1",
                GiaTriHopDong = -100m,
                NgayKy = new DateTime(2026, 1, 1), NgayHetHan = new DateTime(2026, 12, 31)
            };
            TestRunner.AssertThrows<DomainValidationException>(() => hd.Validate());
        });

        runner.Run("UT-07", "ChuDauTu_Validate_ThieuMaSoThue_NemDomainValidation", () =>
        {
            var cdt = new ChuDauTu { Id = "CDT01", TenDoiTac = "Ban QLDA", MaSoThue = "  " };
            TestRunner.AssertThrows<DomainValidationException>(() => cdt.Validate());
        });

        runner.Run("UT-08", "ThanhVien_Validate_ThieuMaPhongBan_NemDomainValidation", () =>
        {
            var tv = new ThanhVien { Id = "TV01", HoTen = "Nguyễn Văn A", MaPhongBan = "   " };
            TestRunner.AssertThrows<DomainValidationException>(() => tv.Validate());
        });

        runner.Run("UT-09", "PhanBo_Validate_ThieuMaThanhVien_NemDomainValidation", () =>
        {
            var pb = new PhanBo
            {
                Id = "PB01", MaDuAn = "DA01", MaThanhVien = "",
                VaiTro = VaiTroPhanBo.GiamSatKyThuat, NgayBatDau = DateTime.Today
            };
            TestRunner.AssertThrows<DomainValidationException>(() => pb.Validate());
        });

        runner.Run("UT-10", "JsonRepository_DuAn_AddVaGetByIdKhongPhanBietHoaThuong", () =>
        {
            string dir = Path.Combine(Path.GetTempPath(), "QLDA_P1_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                var repo = new JsonRepository<DuAn>(dir);
                repo.Add(new DuAn
                {
                    Id = "DA01", TenDuAn = "Dự án thử nghiệm", MaChuDauTu = "CDT01", MaPhong = "PB01",
                    NgayBatDau = DateTime.Today, NgayKetThuc = DateTime.Today.AddDays(30),
                    TongVonDuToan = 1_000_000m, TrangThai = TrangThaiDuAn.DeXuat
                });

                var found = repo.GetById("da01");
                TestRunner.AssertTrue(found is not null, "Phải tìm thấy DA01 khi tra cứu bằng 'da01'.");
                TestRunner.AssertEqual("Dự án thử nghiệm", found!.TenDuAn);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
            }
        });
    }
}
