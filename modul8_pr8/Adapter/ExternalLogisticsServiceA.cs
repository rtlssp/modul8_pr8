namespace modul8_pr8.Adapter;

public class ExternalLogisticsServiceA
{
    public void ShipItem(int itemId)
    {
        Console.WriteLine($"[External A] Отправлен товар #{itemId}.");
    }

    public string TrackShipment(int shipmentId)
    {
        return $"[External A] Статус доставки для {shipmentId}: В пути";
    }

    public double GetShippingPrice(int itemId)
    {
        return 700.0;
    }
}