class Program
{
    public static void Main()
    {
        IApiService api = new ProxyRateLimiting(new RealApiService(), 3, TimeSpan.FromSeconds(1));

        for (int i = 1; i <= 4; i++)
            Console.WriteLine($"{i}: {api.Request("/users")}");

        // Each endpoint has its own limit.
        Console.WriteLine(api.Request("/orders"));

        Thread.Sleep(1100);
        Console.WriteLine("After the window: " + api.Request("/users"));
    }
}
