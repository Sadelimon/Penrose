using System.Net;
using System.Text;

namespace Penrose.Tests;

/// <summary>İstekleri kaydeden ve verilen fonksiyonla yanıtlayan sahte HTTP işleyicisi.</summary>
internal sealed class SahteHttp(Func<HttpRequestMessage, HttpResponseMessage> yanitla) : HttpMessageHandler
{
    public List<HttpRequestMessage> Istekler { get; } = [];
    public List<string?> Govdeler { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        Istekler.Add(request);
        Govdeler.Add(request.Content is null ? null : await request.Content.ReadAsStringAsync(ct));
        return yanitla(request);
    }

    public static HttpResponseMessage Json(string json, HttpStatusCode kod = HttpStatusCode.OK) =>
        new(kod) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    public static string Fixture(string ad) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", ad), Encoding.UTF8);
}
