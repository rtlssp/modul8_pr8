using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace modul8_pr8.Decorator;

public class DateFilterDecorator : ReportDecorator
{
    private DateTime _from;
    private DateTime _to;

    public DateFilterDecorator(IReport report, DateTime from, DateTime to) : base(report)
    {
        _from = from;
        _to = to;
    }

    public override string Generate()
    {
        if (_report is SalesReport sales)
        {
            var filtered = sales.GetData()
                .Where(d => d.Item1 >= _from && d.Item1 <= _to)
                .ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Фильтр по датам: {_from.ToShortDateString()} — {_to.ToShortDateString()}");
            foreach (var record in filtered)
                sb.AppendLine($"{record.Item1.ToShortDateString()} - {record.Item2} тг");

            return sb.ToString();
        }
        return base.Generate();
    }
}