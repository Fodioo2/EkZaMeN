public class ReportFactory
{
    public static IReport Create(string type, string title, List<string> headers, List<List<string>> data)
    {
        if (type == "pdf") return new PDFReport(title, headers, data);
        if (type == "excel") return new ExcelReport(title, headers, data);
        if (type == "html") return new HTMLReport(title, headers, data);
        if (type == "csv") return new CSVReport(title, headers, data);
        return null; 
    }
}