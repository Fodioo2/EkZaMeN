using System;

public class ExcelReport : BaseReport, IReport
{
    public ExcelReport(string t, List<string> h, List<List<string>> d) : base(t, h, d) { }

    public void GenerateContent()
    {
        Console.WriteLine($"Генерируем Excel контент: {title}, колонок: {headers.Count}");
    }

    public void Export()
    {
        Console.WriteLine($"Экспорт Excel в 'report.xlsx' (воображаемый)");
    }

    public object GetReportData()
    {
        return new { Title = title, Columns = headers.Count };
    }
}