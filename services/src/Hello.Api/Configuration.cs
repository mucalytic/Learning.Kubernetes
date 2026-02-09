namespace Hello.Api;

public static class Configuration
{
    public static void HttpClientSettings(HttpClient client)
    {
        client.BaseAddress = new Uri("https://name-api.services-demo.svc.cluster.local");
        client.Timeout = TimeSpan.FromSeconds(10);
    }

    public static HttpMessageHandler HttpMessageHandlerSettings() =>
        new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
}
