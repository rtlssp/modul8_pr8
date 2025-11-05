namespace modul8_pr8.Adapter;

public class LogisticsAdapterC : IInternalDeliveryService
{
    private ExternalLogisticsServiceC _serviceC;

    public LogisticsAdapterC(ExternalLogisticsServiceC serviceC)
    {
        _serviceC = serviceC;
    }

    public void DeliverOrder(string orderId)
    {
        _serviceC.DispatchOrder(orderId);
    }

    public string GetDeliveryStatus(string orderId)
    {
        return _serviceC.QueryStatus(orderId);
    }

    public double CalculateDeliveryCost(string orderId)
    {
        return _serviceC.ComputeCost(orderId);
    }
}