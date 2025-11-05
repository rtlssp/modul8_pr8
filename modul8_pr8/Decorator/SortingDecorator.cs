using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace modul8_pr8.Decorator;

public class SortingDecorator : ReportDecorator
{
    private string _criteria;

    public SortingDecorator(IReport report, string criteria) : base(report)
    {
        _criteria = criteria;
    }

    public override string Generate()
    {
        if (_report is SalesReport sales)
        {
            var data = sales.GetData();
            var sorted = _criteria == "amount"
                ? data.OrderBy(d => d.Item2)
                : data.OrderBy(d => d.Item1);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Сортировка по: {_criteria}");
            foreach (var record in sorted)
                sb.AppendLine($"{record.Item1.ToShortDateString()} - {record.Item2} тг");
            return sb.ToString();
        }

        if (_report is UserReport users)
        {
            var data = users.GetData();
            var sorted = _criteria == "age"
                ? data.OrderBy(u => u.Item2)
                : data.OrderBy(u => u.Item1);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Сортировка по: {_criteria}");
            foreach (var u in sorted)
                sb.AppendLine($"{u.Item1}, возраст {u.Item2}");
            return sb.ToString();
        }

        return base.Generate();
    }
}
