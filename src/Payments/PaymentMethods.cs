namespace Lab02.Payments;

public sealed class CreditCard : IPayable
{
    public void Pay(decimal amount)
    {
        Validate(amount);
        Console.WriteLine($"Оплата картой: {amount:C2}");
    }
    private static void Validate(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Сумма должна быть положительной.");
    }
}

public sealed class Cash : IPayable
{
    public void Pay(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Сумма должна быть положительной.");
        Console.WriteLine($"Оплата наличными: {amount:C2}");
    }
}

public static class PaymentOperations
{
    public static void ProcessPayment(IPayable method, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(method);
        method.Pay(amount);
    }
}
