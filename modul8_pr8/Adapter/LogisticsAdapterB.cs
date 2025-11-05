namespace modul8_pr8.Adapter;

public class LogisticsAdapterB : IInternalDeliveryService
{
    private ExternalLogisticsServiceB _serviceB;

    public LogisticsAdapterB(ExternalLogisticsServiceB serviceB)
    {
        _serviceB = serviceB;
    }

    public void DeliverOrder(string orderId)
    {
        _serviceB.SendPackage(orderId);
    }

    public string GetDeliveryStatus(string orderId)
    {
        return _serviceB.CheckPackageStatus(orderId);
    }

    public double CalculateDeliveryCost(string orderId)
    {
        return _serviceB.EstimateCost(orderId);
    }
}
