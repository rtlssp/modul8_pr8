using System;
using System.Collections.Generic;
using System.Linq;
namespace modul8_pr8.Decorator;

public class CsvExportDecorator : ReportDecorator
{
    public CsvExportDecorator(IReport report) : base(report) { }

    public override string Generate()
    {
        string reportData = _report.Generate();
        return reportData.Replace(" ", ";").Replace("\n", "\n");
    }
}