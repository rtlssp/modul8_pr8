using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace modul8_pr8.Decorator;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        
        IReport report = new SalesReport();
        Console.WriteLine(report.Generate());
        
        report = new DateFilterDecorator(report, new DateTime(2025, 11, 2), new DateTime(2025, 11, 4));
        Console.WriteLine(report.Generate());
        
        report = new SortingDecorator(report, "amount");
        Console.WriteLine(report.Generate());
        
        report = new PdfExportDecorator(report);
        Console.WriteLine(report.Generate());
        
        IReport userReport = new UserReport();
        userReport = new SortingDecorator(userReport, "age");
        userReport = new CsvExportDecorator(userReport);
        Console.WriteLine(userReport.Generate());
    }
}
