using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace modul8_pr8.Decorator;

public class SalesReport : IReport
{
    private List<(DateTime Date, double Amount)> _data;

    public SalesReport()
    {
        // Фиктивные данные
        _data = new List<(DateTime, double)>
        {
            (new DateTime(2025, 11, 1), 1500),
            (new DateTime(2025, 11, 2), 2300),
            (new DateTime(2025, 11, 3), 800),
            (new DateTime(2025, 11, 4), 1250)
        };
    }

    public virtual string Generate()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Отчёт по продажам:");
        foreach (var record in _data)
            sb.AppendLine($"{record.Date.ToShortDateString()} - {record.Amount} тг");
        return sb.ToString();
    }

    public List<(DateTime, double)> GetData() => _data;
}

public class UserReport : IReport
{
    private List<(string Name, int Age)> _users;

    public UserReport()
    {
        _users = new List<(string, int)>
        {
            ("Айжан", 22),
            ("Бекзат", 30),
            ("Марина", 25),
            ("Ержан", 19)
        };
    }

    public virtual string Generate()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Отчёт по пользователям:");
        foreach (var user in _users)
            sb.AppendLine($"{user.Name}, возраст {user.Age}");
        return sb.ToString();
    }

    public List<(string, int)> GetData() => _users;
}