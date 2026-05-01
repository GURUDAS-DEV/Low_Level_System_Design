class Program
{
    public static void Main()
    {
        Checkout(new ProcessPaymentClass());
        Console.WriteLine();
        Checkout(new LegacyGatewayAdapter(new LegacyGateway()));
    }

    // Knows only the interface, so both gateways work here.
    private static void Checkout(IProcessPayment payment)
    {
        payment.Processing(499.99, "INR");
        Console.WriteLine($"Success: {payment.IsPaymentSuccessfully()}, Id: {payment.GetId()}");
    }
}
