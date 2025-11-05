namespace modul8_pr8.Adapter;

public class ExternalLogisticsServiceC
{
    public void DispatchOrder(string id)
    {
        Console.WriteLine($"[External C] Заказ {id} успешно отправлен.");
    }

    public string QueryStatus(string id)
    {
        return $"[External C] Статус заказа {id}: Ожидает получения";
    }

    public double ComputeCost(string id)
    {
        return 550.0;
    }
}