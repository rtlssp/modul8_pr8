using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace modul8_pr8.Decorator;

public class AmountFilterDecorator : ReportDecorator
{
    private double _minAmount;

    public AmountFilterDecorator(IReport report, double minAmount) : base(report)
    {
        _minAmount = minAmount;
    }

    public override string Generate()
    {
        if (_report is SalesReport sales)
        {
            var filtered = sales.GetData()
                .Where(d => d.Item2 >= _minAmount)
                .ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Фильтр по сумме >= {_minAmount}");
            foreach (var record in filtered)
                sb.AppendLine($"{record.Item1.ToShortDateString()} - {record.Item2} тг");

            return sb.ToString();
        }
        return base.Generate();
    }
}