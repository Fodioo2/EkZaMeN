using System.IO;
using System.Linq;

public class CSVReport : BaseReport, IReport
{
    private string csvContent;

    public CSVReport(string t, List<string> h, List<List<string>> d) : base(t, h, d) { }

    public void GenerateContent()
    {
        csvContent = string.Join(",", headers) + "\n";
        foreach (var row in data)
            csvContent += string.Join(",", row) + "\n";
    }

    public void Export()
    {
        File.WriteAllText("report.csv", csvContent);
        Console.WriteLine("CSV экспортирован в report.csv");
    }

    public object GetReportData()
    {
        return csvContent ?? "Нет данных";
    }
}