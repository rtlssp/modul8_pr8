namespace modul8_pr8.Adapter;

public class ExternalLogisticsServiceB
{
    public void SendPackage(string packageInfo)
    {
        Console.WriteLine($"[External B] Пакет '{packageInfo}' отправлен.");
    }

    public string CheckPackageStatus(string trackingCode)
    {
        return $"[External B] Статус для {trackingCode}: Доставлено";
    }

    public double EstimateCost(string trackingCode)
    {
        return 650.0;
    }
}