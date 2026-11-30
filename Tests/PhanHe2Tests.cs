using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Repositories;
using HeThongQuanLyDuAn.Services;
using Xunit;

namespace HeThongQuanLyDuAn.Tests;

public class PhanHe2Tests : IDisposable
{
    private readonly string _tempDir;

    public PhanHe2Tests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "QLDA_Tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    [Fact]
    public void HangMuc_TinhThanhTien_TraVeDungGiaTri()
    {
        var hm = new HangMuc
        {
            Id = "HM01",
            MaHopDong = "HD01",
            TenHangMuc = "Đào đất",
            KhoiLuongDuToan = 100m,
            DonGiaDuToan = 250000m
        };

        Assert.Equal(25000000m, hm.ThanhTien);
    }

    [Fact]
    public void HangMuc_Validate_KhoiLuongAm_NemDomainValidationException()
    {
        var hm = new HangMuc
        {
            Id = "HM01",
            MaHopDong = "HD01",
            TenHangMuc = "Đào đất",
            KhoiLuongDuToan = -5m,
            DonGiaDuToan = 100000m
        };

        Assert.Throws<DomainValidationException>(() => hm.Validate());
    }

    [Fact]
    public void NhatKy_Validate_NoiDungRong_NemDomainValidationException()
    {
        var nk = new NhatKy
        {
            Id = "NK01",
            MaHangMuc = "HM01",
            NgayGhi = DateTime.Today,
            NoiDung = "   "
        };

        Assert.Throws<DomainValidationException>(() => nk.Validate());
    }

    [Fact]
    public void NghiemThu_Validate_HaoHutAm_NemDomainValidationException()
    {
        var nt = new NghiemThu
        {
            Id = "NT01",
            MaHangMuc = "HM01",
            NgayNghiemThu = DateTime.Today,
            KhoiLuongNT = 10m,
            HaoHut = -1m,
            KetQua = KetQuaNghiemThu.Dat
        };

        Assert.Throws<DomainValidationException>(() => nt.Validate());
    }

    [Fact]
    public void KeHoachVon_Validate_NamKhongHopLe_NemDomainValidationException()
    {
        var khv = new KeHoachVon
        {
            Id = "KHV01",
            MaDuAn = "DA01",
            Nam = 1990,
            SoVonPhanBo = 1000000m
        };

        Assert.Throws<DomainValidationException>(() => khv.Validate());
    }

    [Fact]
    public void GiaiNgan_Validate_SoTienBangKhong_NemDomainValidationException()
    {
        var gn = new GiaiNgan
        {
            Id = "GN01",
            MaHopDong = "HD01",
            MaKeHoachVon = "KHV01",
            SoTienGiaiNgan = 0m,
            NgayGiaiNgan = DateTime.Today
        };

        Assert.Throws<DomainValidationException>(() => gn.Validate());
    }

    [Fact]
    public void JsonRepository_AddTrungIdKhongPhanBietHoaThuong_NemDuLieuTrungLapException()
    {
        var repo = new JsonRepository<KeHoachVon>(_tempDir);
        repo.Add(new KeHoachVon { Id = "KHV01", MaDuAn = "DA01", Nam = 2025, SoVonPhanBo = 1000m });

        Assert.Throws<DuLieuTrungLapException>(() =>
            repo.Add(new KeHoachVon { Id = "khv01", MaDuAn = "DA01", Nam = 2026, SoVonPhanBo = 2000m }));
    }

    [Fact]
    public void BaoCaoService_ThongKeVonChuDauTu_TinhDungTongVon()
    {
        var service = TaoBaoCaoServiceVoiDuLieuMau();
        var bang = service.ThongKeVonChuDauTu();

        Assert.Single(bang.Rows);
        Assert.Equal("2", bang.Rows[0][2]);
        Assert.Equal("3,000,000", bang.Rows[0][3]);
    }

    [Fact]
    public void BaoCaoService_DanhSachHangMucKhongDat_LocDungKetQua()
    {
        var service = TaoBaoCaoServiceVoiDuLieuMau();
        var bang = service.DanhSachHangMucKhongDat();

        Assert.Single(bang.Rows);
        Assert.Equal("NT02", bang.Rows[0][0]);
    }

    [Fact]
    public void BaoCaoService_ThongKeGiaiNganTheoQuy_ChiTinhGiaoDichThanhCong()
    {
        var service = TaoBaoCaoServiceVoiDuLieuMau();
        var bang = service.ThongKeGiaiNganTheoQuy();

        Assert.Single(bang.Rows);
        Assert.Equal("Q2", bang.Rows[0][1]);
        Assert.Equal("400,000", bang.Rows[0][3]);
    }

    [Fact]
    public void BaoCaoService_TyLeHoanThanhNhaThau_TinhDungTyLe()
    {
        var service = TaoBaoCaoServiceVoiDuLieuMau();
        var bang = service.TyLeHoanThanhNhaThau();

        Assert.Single(bang.Rows);
        Assert.Equal("1/2", bang.Rows[0][3]);
        Assert.Equal("50.0%", bang.Rows[0][4]);
    }

    [Fact]
    public void BaoCaoService_TienDoGiaiNganDuAn_VaCanhBaoHopDongQuaHan()
    {
        var service = TaoBaoCaoServiceVoiDuLieuMau();
        var tienDo = service.TienDoGiaiNganDuAn();
        var canhBao = service.CanhBaoHopDongQuaHan();

        Assert.Equal(2, tienDo.Rows.Count);
        Assert.Single(canhBao.Rows);
        Assert.Equal("HD01", canhBao.Rows[0][0]);
    }

    private BaoCaoService TaoBaoCaoServiceVoiDuLieuMau()
    {
        var cdtRepo = new JsonRepository<ChuDauTu>(_tempDir);
        var ntRepo = new JsonRepository<NhaThau>(_tempDir);
        var duAnRepo = new JsonRepository<DuAn>(_tempDir);
        var hdRepo = new JsonRepository<HopDong>(_tempDir);
        var hmRepo = new JsonRepository<HangMuc>(_tempDir);
        var nghiemThuRepo = new JsonRepository<NghiemThu>(_tempDir);
        var gnRepo = new JsonRepository<GiaiNgan>(_tempDir);

        cdtRepo.Add(new ChuDauTu { Id = "CDT01", MaSoThue = "0101", TenDoiTac = "Ban QLDA" });
        ntRepo.Add(new NhaThau { Id = "NT01", MaSoThue = "0202", TenDoiTac = "Nhà thầu A", LinhVuc = "Giao thông" });

        duAnRepo.Add(new DuAn
        {
            Id = "DA01", TenDuAn = "Dự án 1", MaChuDauTu = "CDT01", MaPhong = "PB01",
            NgayBatDau = DateTime.Today.AddDays(-100), NgayKetThuc = DateTime.Today.AddDays(100),
            TongVonDuToan = 1000000m, TrangThai = TrangThaiDuAn.DangThucHien
        });
        duAnRepo.Add(new DuAn
        {
            Id = "DA02", TenDuAn = "Dự án 2", MaChuDauTu = "CDT01", MaPhong = "PB01",
            NgayBatDau = DateTime.Today.AddDays(-50), NgayKetThuc = DateTime.Today.AddDays(150),
            TongVonDuToan = 2000000m, TrangThai = TrangThaiDuAn.PheDuyet
        });

        hdRepo.Add(new HopDong
        {
            Id = "HD01", MaDuAn = "DA01", MaNhaThau = "NT01", TenHopDong = "HĐ 1",
            GiaTriHopDong = 800000m, NgayKy = DateTime.Today.AddDays(-60), NgayHetHan = DateTime.Today.AddDays(10)
        });

        hmRepo.Add(new HangMuc
        {
            Id = "HM01", MaHopDong = "HD01", TenHangMuc = "HM 1",
            KhoiLuongDuToan = 10m, DonGiaDuToan = 40000m, TrangThai = TrangThaiHangMuc.HoanThanh
        });
        hmRepo.Add(new HangMuc
        {
            Id = "HM02", MaHopDong = "HD01", TenHangMuc = "HM 2",
            KhoiLuongDuToan = 10m, DonGiaDuToan = 40000m, TrangThai = TrangThaiHangMuc.DangThiCong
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
            SoTienGiaiNgan = 400000m, NgayGiaiNgan = new DateTime(2025, 5, 15),
            TrangThai = TrangThaiGiaiNgan.ThanhCong
        });
        gnRepo.Add(new GiaiNgan
        {
            Id = "GN02", MaHopDong = "HD01", MaKeHoachVon = "KHV01",
            SoTienGiaiNgan = 100000m, NgayGiaiNgan = new DateTime(2025, 5, 20),
            TrangThai = TrangThaiGiaiNgan.GiaoDichLoi
        });

        return new BaoCaoService(cdtRepo, ntRepo, duAnRepo, hdRepo, hmRepo, nghiemThuRepo, gnRepo);
    }
}
