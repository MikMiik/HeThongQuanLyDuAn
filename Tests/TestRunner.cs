using System.Diagnostics;
using System.Text;

namespace HeThongQuanLyDuAn.Tests;

public class TestRunner
{
    private readonly List<string> _logs = new();
    public int Passed { get; private set; }
    public int Failed { get; private set; }
    public int Total => Passed + Failed;

    public void Run(string code, string name, Action testAction)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            testAction();
            sw.Stop();
            Passed++;
            Log($"[PASS] {code} | {name} ({sw.ElapsedMilliseconds} ms)");
        }
        catch (Exception ex)
        {
            sw.Stop();
            Failed++;
            Log($"[FAIL] {code} | {name} ({sw.ElapsedMilliseconds} ms) -> {ex.Message}");
        }
    }

    public static void AssertEqual<T>(T expected, T actual, string? message = null)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            string detail = message ?? $"Kỳ vọng '{expected}', thực tế '{actual}'.";
            throw new Exception(detail);
        }
    }

    public static void AssertTrue(bool condition, string message = "Điều kiện không thỏa mãn.")
    {
        if (!condition)
            throw new Exception(message);
    }

    public static TException AssertThrows<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException ex)
        {
            return ex;
        }
        catch (Exception ex)
        {
            throw new Exception($"Kỳ vọng ngoại lệ {typeof(TException).Name}, thực tế ném {ex.GetType().Name}: {ex.Message}");
        }

        throw new Exception($"Kỳ vọng ngoại lệ {typeof(TException).Name}, nhưng không có ngoại lệ nào được ném.");
    }

    public void SaveLogAndPrintSummary(string logPath)
    {
        string summary = $"Tổng kết: {Passed}/{Total} ĐẠT, {Failed} LỖI (Thời điểm: {DateTime.Now:dd/MM/yyyy HH:mm:ss})";
        _logs.Add(new string('-', 72));
        _logs.Add(summary);

        Console.WriteLine(new string('-', 72));
        Console.WriteLine(summary);

        File.WriteAllLines(logPath, _logs, Encoding.UTF8);
        Console.WriteLine($"Đã ghi log kiểm thử tại: {logPath}");
    }

    private void Log(string line)
    {
        _logs.Add(line);
        Console.WriteLine(line);
    }
}
