using Hello.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("name-api", Configuration.HttpClientSettings);

var app = builder.Build();

app.MapGet("/", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("name-api");
    var response = await client.GetAsync("/");
    var name = await response.Content.ReadAsStringAsync();
    return Results.Ok($"Hello {name}!");
});

app.Run();
