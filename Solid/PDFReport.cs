using System;

public class PDFReport : BaseReport, IReport
{
    public PDFReport(string t, List<string> h, List<List<string>> d) : base(t, h, d) { }

    public void GenerateContent()
    {
        Console.WriteLine($"Генерируем PDF контент: {title}, строк: {data.Count}");
    }

    public void Export()
    {
        Console.WriteLine($"Экспорт PDF в файл 'report.pdf' (ненастоящий)");
    }

    public object GetReportData()
    {
        return new { Title = title, Rows = data.Count };
    }
}