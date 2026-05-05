// Allows a limited number of requests per endpoint within a sliding time window.
class ProxyRateLimiting : IApiService
{
    private readonly IApiService realService;
    private readonly int maxRequests;
    private readonly TimeSpan window;
    private readonly Dictionary<string, Queue<DateTime>> requestRecord = new Dictionary<string, Queue<DateTime>>();

    public ProxyRateLimiting(IApiService realService, int maxRequests, TimeSpan window)
    {
        this.realService = realService;
        this.maxRequests = maxRequests;
        this.window = window;
    }

    public string Request(string endpoint)
    {
        if (!requestRecord.TryGetValue(endpoint, out var record))
        {
            record = new Queue<DateTime>();
            requestRecord[endpoint] = record;
        }

        DateTime now = DateTime.UtcNow;

        // Forget requests that have left the window.
        while (record.Count > 0 && now - record.Peek() >= window)
            record.Dequeue();

        if (record.Count >= maxRequests)
            return $"Rate limit exceeded for {endpoint}";

        record.Enqueue(now);
        return realService.Request(endpoint);
    }
}
