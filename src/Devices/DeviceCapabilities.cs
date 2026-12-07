namespace Lab02.Devices;

// Узкие контракты: каждый клиент зависит только от нужной способности.
public interface IPrinter { void Print(string document); }
public interface IScanner { void Scan(); }
public interface IFax { void SendFax(string number, string document); }
