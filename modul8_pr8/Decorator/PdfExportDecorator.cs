using System;
using System.Collections.Generic;
using System.Linq;
namespace modul8_pr8.Decorator;

public class PdfExportDecorator : ReportDecorator
{
    public PdfExportDecorator(IReport report) : base(report) { }

    public override string Generate()
    {
        string reportData = _report.Generate();
        return $"[PDF Файл]\n====================\n{reportData}\n====================";
    }
}