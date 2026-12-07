using System.Globalization;
using HeThongQuanLyDuAn.Interfaces;
using Spectre.Console;

namespace HeThongQuanLyDuAn.Views;

public abstract class BaseConsoleView : IView
{
    protected const string DateFormat = "dd/MM/yyyy";

    public abstract void ShowMenu();

    public virtual void ShowMessage(string msg)
    {
        AnsiConsole.MarkupLine($"[green]{Markup.Escape(msg)}[/]");
    }

    public virtual void ShowError(string err)
    {
        AnsiConsole.MarkupLine($"[red][[LỖI]] {Markup.Escape(err)}[/]");
    }

    protected void ShowWarning(string msg)
    {
        AnsiConsole.MarkupLine($"[yellow][[CẢNH BÁO]] {Markup.Escape(msg)}[/]");
    }

    protected void ShowTitle(string title)
    {
        AnsiConsole.WriteLine();
        var rule = new Rule($"[bold cyan]{Markup.Escape(title.ToUpper())}[/]")
        {
            Justification = Justify.Left
        };
        AnsiConsole.Write(rule);
    }


    protected string ReadString(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string value = (Console.ReadLine() ?? string.Empty).Trim();

            if (value.Length > 0 || allowEmpty) return value;
            ShowError("Không được để trống.");
        }
    }

    protected int ReadInt(string prompt)
    {
        while (true)
        {
            string s = ReadString(prompt);
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
                return v;
            ShowError("Vui lòng nhập một số nguyên hợp lệ.");
        }
    }

    protected int ReadMenuChoice(int min, int max, string prompt = "Chọn chức năng")
    {
        while (true)
        {
            int choice = ReadInt(prompt);
            if (choice >= min && choice <= max) return choice;
            ShowError($"Lựa chọn phải nằm trong khoảng {min} - {max}.");
        }
    }

    protected decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string s = ReadString(prompt).Replace(",", "").Replace(" ", "");
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal v))
                return v;
            ShowError("Vui lòng nhập một số hợp lệ (ví dụ: 1500000 hoặc 1500000.5).");
        }
    }

    protected DateTime ReadDate(string prompt)
    {
        while (true)
        {
            string s = ReadString($"{prompt} ({DateFormat})");
            if (DateTime.TryParseExact(s, DateFormat, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime d))
                return d;
            ShowError($"Ngày không hợp lệ. Định dạng đúng: {DateFormat}.");
        }
    }

    protected bool Confirm(string prompt)
    {
        while (true)
        {
            string s = ReadString($"{prompt} (y/n)").ToLowerInvariant();
            if (s is "y" or "yes" or "c" or "co" or "có") return true;
            if (s is "n" or "no" or "k" or "khong" or "không") return false;
            ShowError("Vui lòng nhập y hoặc n.");
        }
    }

    protected void Pause()
    {
        Console.WriteLine();
        Console.Write("Nhấn Enter để tiếp tục...");
        Console.ReadLine();
    }

    protected void ShowTable(string[] headers, List<string[]> rows)
    {
        if (rows.Count == 0)
        {
            ShowWarning("Chưa có dữ liệu.");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey);

        foreach (string header in headers)
        {
            table.AddColumn(new TableColumn($"[bold cyan]{Markup.Escape(header)}[/]"));
        }

        foreach (var row in rows)
        {
            var cells = new string[headers.Length];
            for (int i = 0; i < headers.Length; i++)
            {
                string val = i < row.Length ? (row[i] ?? string.Empty) : string.Empty;
                cells[i] = Markup.Escape(val);
            }
            table.AddRow(cells);
        }

        AnsiConsole.Write(table);
    }

    public void HienThiBangThamChieu(string tieuDe, string[] headers, List<string[]> rows)
    {
        ShowTitle(tieuDe);
        ShowTable(headers, rows);
    }
}