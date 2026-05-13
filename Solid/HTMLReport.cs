using System.IO;

public class HTMLReport : BaseReport, IReport
{
    private string htmlContent;

    public HTMLReport(string t, List<string> h, List<List<string>> d) : base(t, h, d) { }

    public void GenerateContent()
    {
        htmlContent = $"<html><body><h1>{title}</h1><table border=1><tr>";
        foreach (var h in headers) htmlContent += $"<th>{h}</th>";
        htmlContent += "</tr>";
        foreach (var row in data)
        {
            htmlContent += "<tr>";
            foreach (var cell in row) htmlContent += $"<td>{cell}</td>";
            htmlContent += "</tr>";
        }
        htmlContent += "</table></body></html>";
    }

    public void Export()
    {
        File.WriteAllText("report.html", htmlContent);
        Console.WriteLine("HTML экспортирован в report.html");
    }

    public object GetReportData()
    {
        return htmlContent ?? "Контент не сгенерирован";
    }
}