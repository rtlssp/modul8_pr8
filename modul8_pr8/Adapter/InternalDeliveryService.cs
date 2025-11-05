namespace modul8_pr8.Adapter;

public class InternalDeliveryService : IInternalDeliveryService
{
    private Dictionary<string, string> _statuses = new();

    public void DeliverOrder(string orderId)
    {
        Console.WriteLine($"[Internal] Заказ {orderId} отправлен внутренней службой доставки.");
        _statuses[orderId] = "Доставляется";
    }

    public string GetDeliveryStatus(string orderId)
    {
        if (_statuses.ContainsKey(orderId))
            return _statuses[orderId];
        return "Не найден";
    }

    public double CalculateDeliveryCost(string orderId)
    {
        return 500.0; 
    }
}