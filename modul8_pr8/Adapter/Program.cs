using System;
using System.Collections.Generic;
namespace modul8_pr8.Adapter;

public class Programa
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Система логистики ===");
        Console.WriteLine("Выберите службу доставки: internal / a / b / c");
        string choice = Console.ReadLine();

        IInternalDeliveryService deliveryService = DeliveryServiceFactory.GetDeliveryService(choice);

        string orderId = "123";
        deliveryService.DeliverOrder(orderId);
        Console.WriteLine(deliveryService.GetDeliveryStatus(orderId));
        Console.WriteLine($"Стоимость доставки: {deliveryService.CalculateDeliveryCost(orderId)} тг");

        Console.WriteLine("\nРабота завершена.");
    }
}