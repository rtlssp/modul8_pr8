using System;
using System.Collections.Generic;
namespace modul8_pr8.Adapter;

public static class DeliveryServiceFactory
{
    public static IInternalDeliveryService GetDeliveryService(string type)
    {
        switch (type.ToLower())
        {
            case "internal":
                return new InternalDeliveryService();
            case "a":
                return new LogisticsAdapterA(new ExternalLogisticsServiceA()); 
            case "b":
                return new LogisticsAdapterB(new ExternalLogisticsServiceB());
            case "c":
                return new LogisticsAdapterC(new ExternalLogisticsServiceC());
            default:
                throw new ArgumentException("Неизвестный тип службы доставки");
        }
    }
}