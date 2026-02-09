namespace Hello.Api;

public static class Configuration
{
    public static void HttpClientSettings(HttpClient client)
    {
        client.BaseAddress = new Uri("http://name-api.services-demo.svc.cluster.local");
        client.Timeout = TimeSpan.FromSeconds(10);
    }
}
