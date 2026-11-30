namespace HeThongQuanLyDuAn.Interfaces;

public record BaoCaoBang(string[] Headers, List<string[]> Rows);

public interface IBaoCaoService
{
    BaoCaoBang ThongKeVonChuDauTu();
    BaoCaoBang DanhSachHangMucKhongDat();
    BaoCaoBang ThongKeGiaiNganTheoQuy();
    BaoCaoBang TyLeHoanThanhNhaThau();
    BaoCaoBang TienDoGiaiNganDuAn();
    BaoCaoBang CanhBaoHopDongQuaHan();
}
