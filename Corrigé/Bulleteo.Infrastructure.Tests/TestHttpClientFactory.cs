namespace Bulleteo.Infrastructure.Tests;

public sealed class TestHttpClientFactory(HttpMessageHandler handler)
    : IHttpClientFactory, IDisposable
{
    public HttpClient CreateClient(string name)
    {
        return name != "OpenMeteo"
            ? throw new ArgumentOutOfRangeException(name)
            : new(handler) { BaseAddress = new Uri("https://api.open-meteo.com/v1/forecast") };
    }

    public void Dispose()
    {
        if (handler is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}
