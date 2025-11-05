namespace modul8_pr8.Adapter;

public interface IInternalDeliveryService
{
    void DeliverOrder(string orderId);
    string GetDeliveryStatus(string orderId);
    double CalculateDeliveryCost(string orderId);
}