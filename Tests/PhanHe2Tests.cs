using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Repositories;
using HeThongQuanLyDuAn.Services;

namespace HeThongQuanLyDuAn.Tests;

public static class PhanHe2Tests
{
    public static void RunAll(TestRunner runner)
    {
        runner.Run("UT-11", "HangMuc_TinhThanhTien_TraVeDungGiaTri", () =>
        {
            var hm = new HangMuc
            {
                Id = "HM01", MaHopDong = "HD01", TenHangMuc = "Đào đất",
                KhoiLuongDuToan = 100m, DonGiaDuToan = 250_000m
            };
            TestRunner.AssertEqual(25_000_000m, hm.ThanhTien);
        });

        runner.Run("UT-12", "HangMuc_Validate_KhoiLuongAm_NemDomainValidation", () =>
        {
            var hm = new HangMuc
            {
                Id = "HM01", MaHopDong = "HD01", TenHangMuc = "Đào đất",
                KhoiLuongDuToan = -5m, DonGiaDuToan = 100_000m
            };
            TestRunner.AssertThrows<DomainValidationException>(() => hm.Validate());
        });

        runner.Run("UT-13", "NhatKy_Validate_NoiDungRong_NemDomainValidation", () =>
        {
            var nk = new NhatKy { Id = "NK01", MaHangMuc = "HM01", NgayGhi = DateTime.Today, NoiDung = "   " };
            TestRunner.AssertThrows<DomainValidationException>(() => nk.Validate());
        });

        runner.Run("UT-14", "NghiemThu_Validate_HaoHutAm_NemDomainValidation", () =>
        {
            var nt = new NghiemThu
            {
                Id = "NT01", MaHangMuc = "HM01", NgayNghiemThu = DateTime.Today,
                KhoiLuongNT = 10m, HaoHut = -1m, KetQua = KetQuaNghiemThu.Dat
            };
            TestRunner.AssertThrows<DomainValidationException>(() => nt.Validate());
        });

        runner.Run("UT-15", "KeHoachVon_Validate_NamKhongHopLe_NemDomainValidation", () =>
        {
            var khv = new KeHoachVon { Id = "KHV01", MaDuAn = "DA01", Nam = 1990, SoVonPhanBo = 1_000_000m };
            TestRunner.AssertThrows<DomainValidationException>(() => khv.Validate());
        });

        runner.Run("UT-16", "GiaiNgan_Validate_SoTienBangKhong_NemDomainValidation", () =>
        {
            var gn = new GiaiNgan
            {
                Id = "GN01", MaHopDong = "HD01", MaKeHoachVon = "KHV01",
                SoTienGiaiNgan = 0m, NgayGiaiNgan = DateTime.Today
            };
            TestRunner.AssertThrows<DomainValidationException>(() => gn.Validate());
        });

        runner.Run("UT-17", "JsonRepository_AddTrungIdKhongPhanBietHoaThuong_NemDuLieuTrungLap", () =>
            VoiThuMucTam(dir =>
            {
                var repo = new JsonRepository<KeHoachVon>(dir);
                repo.Add(new KeHoachVon { Id = "KHV01", MaDuAn = "DA01", Nam = 2025, SoVonPhanBo = 1000m });
                TestRunner.AssertThrows<DuLieuTrungLapException>(() =>
                    repo.Add(new KeHoachVon { Id = "khv01", MaDuAn = "DA01", Nam = 2026, SoVonPhanBo = 2000m }));
            }));

        runner.Run("UT-18", "BaoCaoService_ThongKeVonChuDauTu_TinhDungTongVon", () =>
            VoiThuMucTam(dir =>
            {
                var bang = TaoBaoCaoServiceVoiDuLieuMau(dir).ThongKeVonChuDauTu();
                TestRunner.AssertEqual(1, bang.Rows.Count);
                TestRunner.AssertEqual("2", bang.Rows[0][2]);
                TestRunner.AssertEqual("3,000,000", bang.Rows[0][3]);
            }));

        runner.Run("UT-19", "BaoCaoService_DanhSachHangMucKhongDat_LocDungKetQua", () =>
            VoiThuMucTam(dir =>
            {
                var bang = TaoBaoCaoServiceVoiDuLieuMau(dir).DanhSachHangMucKhongDat();
                TestRunner.AssertEqual(1, bang.Rows.Count);
                TestRunner.AssertEqual("NT02", bang.Rows[0][0]);
            }));

        runner.Run("UT-20", "BaoCaoService_ThongKeGiaiNganTheoQuy_ChiTinhGiaoDichThanhCong", () =>
            VoiThuMucTam(dir =>
            {
                var bang = TaoBaoCaoServiceVoiDuLieuMau(dir).ThongKeGiaiNganTheoQuy();
                TestRunner.AssertEqual(1, bang.Rows.Count);
                TestRunner.AssertEqual("Q2", bang.Rows[0][1]);
                TestRunner.AssertEqual("400,000", bang.Rows[0][3]);
            }));

        runner.Run("UT-21", "BaoCaoService_TyLeHoanThanhNhaThau_TinhDungTyLe", () =>
            VoiThuMucTam(dir =>
            {
                var bang = TaoBaoCaoServiceVoiDuLieuMau(dir).TyLeHoanThanhNhaThau();
                TestRunner.AssertEqual(1, bang.Rows.Count);
                TestRunner.AssertEqual("1/2", bang.Rows[0][3]);
                TestRunner.AssertEqual("50.0%", bang.Rows[0][4]);
            }));

        runner.Run("UT-22", "BaoCaoService_TienDoGiaiNganDuAn_VaCanhBaoHopDongQuaHan", () =>
            VoiThuMucTam(dir =>
            {
                var service = TaoBaoCaoServiceVoiDuLieuMau(dir);
                var tienDo = service.TienDoGiaiNganDuAn();
                var canhBao = service.CanhBaoHopDongQuaHan();
                TestRunner.AssertEqual(2, tienDo.Rows.Count);
                TestRunner.AssertEqual(1, canhBao.Rows.Count);
                TestRunner.AssertEqual("HD01", canhBao.Rows[0][0]);
            }));
    }

    private static void VoiThuMucTam(Action<string> action)
    {
        string dir = Path.Combine(Path.GetTempPath(), "QLDA_P2_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            action(dir);
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }
    }

    private static BaoCaoService TaoBaoCaoServiceVoiDuLieuMau(string dir)
    {
        var cdtRepo = new JsonRepository<ChuDauTu>(dir);
        var ntRepo = new JsonRepository<NhaThau>(dir);
        var duAnRepo = new JsonRepository<DuAn>(dir);
        var hdRepo = new JsonRepository<HopDong>(dir);
        var hmRepo = new JsonRepository<HangMuc>(dir);
        var nghiemThuRepo = new JsonRepository<NghiemThu>(dir);
        var gnRepo = new JsonRepository<GiaiNgan>(dir);

        cdtRepo.Add(new ChuDauTu { Id = "CDT01", MaSoThue = "0101", TenDoiTac = "Ban QLDA" });
        ntRepo.Add(new NhaThau { Id = "NT01", MaSoThue = "0202", TenDoiTac = "Nhà thầu A", LinhVuc = "Giao thông" });

        duAnRepo.Add(new DuAn
        {
            Id = "DA01", TenDuAn = "Dự án 1", MaChuDauTu = "CDT01", MaPhong = "PB01",
            NgayBatDau = DateTime.Today.AddDays(-100), NgayKetThuc = DateTime.Today.AddDays(100),
            TongVonDuToan = 1_000_000m, TrangThai = TrangThaiDuAn.DangThucHien
        });
        duAnRepo.Add(new DuAn
        {
            Id = "DA02", TenDuAn = "Dự án 2", MaChuDauTu = "CDT01", MaPhong = "PB01",
            NgayBatDau = DateTime.Today.AddDays(-50), NgayKetThuc = DateTime.Today.AddDays(150),
            TongVonDuToan = 2_000_000m, TrangThai = TrangThaiDuAn.PheDuyet
        });

        hdRepo.Add(new HopDong
        {
            Id = "HD01", MaDuAn = "DA01", MaNhaThau = "NT01", TenHopDong = "HĐ 1",
            GiaTriHopDong = 800_000m, NgayKy = DateTime.Today.AddDays(-60), NgayHetHan = DateTime.Today.AddDays(10)
        });

        hmRepo.Add(new HangMuc
        {
            Id = "HM01", MaHopDong = "HD01", TenHangMuc = "HM 1",
            KhoiLuongDuToan = 10m, DonGiaDuToan = 40_000m, TrangThai = TrangThaiHangMuc.HoanThanh
        });
        hmRepo.Add(new HangMuc
        {
            Id = "HM02", MaHopDong = "HD01", TenHangMuc = "HM 2",
            KhoiLuongDuToan = 10m, DonGiaDuToan = 40_000m, TrangThai = TrangThaiHangMuc.DangThiCong
        });

        nghiemThuRepo.Add(new NghiemThu
        {
            Id = "NT01", MaHangMuc = "HM01", NgayNghiemThu = DateTime.Today.AddDays(-10),
            KhoiLuongNT = 10m, KetQua = KetQuaNghiemThu.Dat
        });
        nghiemThuRepo.Add(new NghiemThu
        {
            Id = "NT02", MaHangMuc = "HM02", NgayNghiemThu = DateTime.Today.AddDays(-5),
            KhoiLuongNT = 5m, KetQua = KetQuaNghiemThu.KhongDat, GhiChu = "Chưa đạt"
        });

        gnRepo.Add(new GiaiNgan
        {
            Id = "GN01", MaHopDong = "HD01", MaKeHoachVon = "KHV01",
            SoTienGiaiNgan = 400_000m, NgayGiaiNgan = new DateTime(2025, 5, 15),
            TrangThai = TrangThaiGiaiNgan.ThanhCong
        });
        gnRepo.Add(new GiaiNgan
        {
            Id = "GN02", MaHopDong = "HD01", MaKeHoachVon = "KHV01",
            SoTienGiaiNgan = 100_000m, NgayGiaiNgan = new DateTime(2025, 5, 20),
            TrangThai = TrangThaiGiaiNgan.GiaoDichLoi
        });

        return new BaoCaoService(cdtRepo, ntRepo, duAnRepo, hdRepo, hmRepo, nghiemThuRepo, gnRepo);
    }
}
