namespace modul8_pr8.Adapter;

public class LogisticsAdapterA : IInternalDeliveryService
{
    private ExternalLogisticsServiceA _serviceA;

    public LogisticsAdapterA(ExternalLogisticsServiceA serviceA)
    {
        _serviceA = serviceA;
    }

    public void DeliverOrder(string orderId)
    {
        try
        {
            int id = int.Parse(orderId);
            _serviceA.ShipItem(id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AdapterA Error] {ex.Message}");
        }
    }

    public string GetDeliveryStatus(string orderId)
    {
        try
        {
            int id = int.Parse(orderId);
            return _serviceA.TrackShipment(id);
        }
        catch (Exception ex)
        {
            return $"[AdapterA Error] {ex.Message}";
        }
    }

    public double CalculateDeliveryCost(string orderId)
    {
        return _serviceA.GetShippingPrice(int.Parse(orderId));
    }
}
