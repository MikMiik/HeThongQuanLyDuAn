using System.Text;
using System.Text.Json;
using HeThongQuanLyDuAn.Controllers;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Repositories;
using HeThongQuanLyDuAn.Services;
using HeThongQuanLyDuAn.Views;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string configuredDataDir = "Data";
string configPath = File.Exists("appsettings.json")
    ? "appsettings.json"
    : Path.Combine(AppContext.BaseDirectory, "appsettings.json");

if (File.Exists(configPath))
{
    try
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
        if (doc.RootElement.TryGetProperty("DataDirectory", out var prop) &&
            !string.IsNullOrWhiteSpace(prop.GetString()))
        {
            configuredDataDir = prop.GetString()!.Trim();
        }
    }
    catch
    {
        configuredDataDir = "Data";
    }
}

string dataFolder = Directory.Exists(configuredDataDir)
    ? configuredDataDir
    : Path.Combine(AppContext.BaseDirectory, configuredDataDir);

var chuDauTuRepo = new JsonRepository<ChuDauTu>(dataFolder);
var nhaThauRepo = new JsonRepository<NhaThau>(dataFolder);
var duAnRepo = new JsonRepository<DuAn>(dataFolder);
var phongBanRepo = new JsonRepository<PhongBan>(dataFolder);
var thanhVienRepo = new JsonRepository<ThanhVien>(dataFolder);
var phanBoRepo = new JsonRepository<PhanBo>(dataFolder);
var hopDongRepo = new JsonRepository<HopDong>(dataFolder);
var hangMucRepo = new JsonRepository<HangMuc>(dataFolder);
var nhatKyRepo = new JsonRepository<NhatKy>(dataFolder);
var nghiemThuRepo = new JsonRepository<NghiemThu>(dataFolder);
var keHoachVonRepo = new JsonRepository<KeHoachVon>(dataFolder);
var giaiNganRepo = new JsonRepository<GiaiNgan>(dataFolder);

var baoCaoService = new BaoCaoService(
    chuDauTuRepo,
    nhaThauRepo,
    duAnRepo,
    hopDongRepo,
    hangMucRepo,
    nghiemThuRepo,
    giaiNganRepo);

var duAnCtrl = new DuAnController(
    new DuAnView(), duAnRepo, chuDauTuRepo, nhaThauRepo, phongBanRepo, phanBoRepo, hopDongRepo, keHoachVonRepo);

var nhanSuCtrl = new NhanSuController(
    new NhanSuView(), phongBanRepo, thanhVienRepo, phanBoRepo, duAnRepo);

var hopDongCtrl = new HopDongController(
    new HopDongView(), hopDongRepo, duAnRepo, nhaThauRepo, hangMucRepo, giaiNganRepo);

var thiCongCtrl = new ThiCongController(
    new ThiCongView(), hangMucRepo, nhatKyRepo, nghiemThuRepo, hopDongRepo, duAnRepo);

var taiChinhCtrl = new TaiChinhController(
    new TaiChinhView(), keHoachVonRepo, giaiNganRepo, duAnRepo, hopDongRepo, hangMucRepo, nghiemThuRepo);

var baoCaoCtrl = new BaoCaoController(
    new BaoCaoView(), baoCaoService);

var mainController = new MainController(
    new MainView(),
    duAnCtrl,
    nhanSuCtrl,
    hopDongCtrl,
    thiCongCtrl,
    taiChinhCtrl,
    baoCaoCtrl);

mainController.Run();
