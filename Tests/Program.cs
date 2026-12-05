using System.Text;
using HeThongQuanLyDuAn.Tests;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== CHẠY BỘ TỰ KIỂM THỬ HỆ THỐNG QUẢN LÝ DỰ ÁN ĐẦU TƯ CÔNG ===");
var runner = new TestRunner();

PhanHe1Tests.RunAll(runner);
PhanHe2Tests.RunAll(runner);

string logPath = Path.Combine(AppContext.BaseDirectory, "test_results.log");
runner.SaveLogAndPrintSummary(logPath);

return runner.Failed == 0 ? 0 : 1;
