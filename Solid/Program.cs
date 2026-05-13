using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var headers = new List<string> { "Имя", "Возраст" };
        var data = new List<List<string>>
        {
            new List<string> { "Анна", "25" },
            new List<string> { "Борис", "30" }
        };

        Console.Write("Выберите тип (pdf, excel, html, csv): ");
        string choice = Console.ReadLine().ToLower();

        IReport report = ReportFactory.Create(choice, "Сотрудники", headers, data);
        if (report == null)
        {
            Console.WriteLine("Неизвестный тип");
            return;
        }

        report.GenerateContent();
        report.Export();
        Console.WriteLine($"Данные отчёта: {report.GetReportData()}");

        Console.WriteLine("Готово");
        Console.ReadKey();
    }
}