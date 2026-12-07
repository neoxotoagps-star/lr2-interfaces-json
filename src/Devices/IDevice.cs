namespace Lab02.Devices;

// Учебный «толстый» интерфейс — намеренно показывает исходную проблему ISP.
public interface IDevice
{
    void Print(string document);
    void Scan();
    void SendFax(string number, string document);
}
