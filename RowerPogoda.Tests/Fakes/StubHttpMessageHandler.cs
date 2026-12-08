using System.Net;
using System.Text;

namespace RowerPogoda.Tests.Fakes;

/// <summary>Atrapa handlera HTTP zwracająca z góry zadaną odpowiedź - testy nie łączą się z prawdziwym API.</summary>
public sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;

    /// <summary>Adres ostatniego zapytania wysłanego przez testowany serwis.</summary>
    public Uri? LastRequestUri { get; private set; }

    public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) => _respond = respond;

    /// <summary>Tworzy handler zwracający podany JSON ze statusem 200.</summary>
    public static StubHttpMessageHandler Json(string json) => new(_ => new HttpResponseMessage(HttpStatusCode.OK)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    });

    /// <summary>Tworzy handler symulujący brak połączenia z internetem.</summary>
    public static StubHttpMessageHandler NoInternet() => new(_ => throw new HttpRequestException("Brak internetu"));

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequestUri = request.RequestUri;
        return Task.FromResult(_respond(request));
    }
}
