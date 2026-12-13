using System.Text.Json;
using Penrose.Core.Servisler;

namespace Penrose.Data.Ayarlar;

/// <summary>appsettings.json'dan okunan gizli ayarlar. Dosya repoya girmez.</summary>
public sealed record PenroseAyarlari(string TmdbApiKey, string FirebaseApiKey, string FirebaseDatabaseUrl)
{
    public const string DosyaAdi = "appsettings.json";

    public static PenroseAyarlari Yukle(string klasor)
    {
        var yol = Path.Combine(klasor, DosyaAdi);
        if (!File.Exists(yol))
            throw new PenroseException($"{DosyaAdi} bulunamadı. appsettings.example.json dosyasını {DosyaAdi} olarak kopyalayıp anahtarlarınızı girin.");

        JsonElement kok;
        try { kok = JsonDocument.Parse(File.ReadAllText(yol)).RootElement; }
        catch (JsonException ex) { throw new PenroseException($"{DosyaAdi} geçerli bir JSON değil.", ex); }

        string Oku(string bolum, string alan)
        {
            var deger = kok.TryGetProperty(bolum, out var b) && b.TryGetProperty(alan, out var a) ? a.GetString() : null;
            if (string.IsNullOrWhiteSpace(deger) || deger.Contains("ANAHTARINIZ") || deger.Contains("PROJE-"))
                throw new PenroseException($"{DosyaAdi} eksik veya hatalı: {bolum}:{alan}");
            return deger.Trim();
        }

        var url = Oku("Firebase", "DatabaseUrl");
        return new PenroseAyarlari(Oku("Tmdb", "ApiKey"), Oku("Firebase", "ApiKey"), url.EndsWith('/') ? url : url + "/");
    }
}
