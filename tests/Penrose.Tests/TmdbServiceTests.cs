using System.Net;
using Penrose.Core.Models;
using Penrose.Data.Ayarlar;
using Penrose.Data.Tmdb;

namespace Penrose.Tests;

public class TmdbServiceTests
{
    private static readonly PenroseAyarlari Ayar = new("tmdb-key", "fb", "https://x/");

    private static (TmdbService, SahteHttp) Servis(Func<HttpRequestMessage, HttpResponseMessage>? ozel = null)
    {
        var http = new SahteHttp(r => ozel?.Invoke(r) ?? Varsayilan(r));
        return (new TmdbService(new HttpClient(http), Ayar), http);
    }

    private static HttpResponseMessage Varsayilan(HttpRequestMessage r)
    {
        var yol = r.RequestUri!.AbsolutePath;
        return yol switch
        {
            "/3/search/multi" => SahteHttp.Json(SahteHttp.Fixture("tmdb_multi.json")),
            "/3/tv/94997" => SahteHttp.Json(SahteHttp.Fixture("tmdb_tv_detay.json")),
            "/3/movie/27205" => SahteHttp.Json(SahteHttp.Fixture("tmdb_film_detay.json")),
            _ when yol.StartsWith("/3/tv/94997/season/") => SahteHttp.Json(SahteHttp.Fixture("tmdb_sezon.json")
                .Replace("\"season_number\": 1", $"\"season_number\": {yol.Split('/')[^1]}")),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound),
        };
    }

    [Fact]
    public async Task Multi_kisi_sonuclarini_atar_tipleri_ayirir()
    {
        var (s, http) = Servis();
        var sonuc = await s.AraAsync("dark");

        Assert.Equal(8, sonuc.Count);
        Assert.IsType<Film>(sonuc.Single(y => y.Baslik == "Kara Şövalye"));
        Assert.All(sonuc.Where(y => y.Baslik != "Kara Şövalye"), y => Assert.IsType<Dizi>(y));
        var q = http.Istekler[0].RequestUri!.Query;
        Assert.Contains("api_key=tmdb-key", q);
        Assert.Contains("language=tr-TR", q);
        Assert.Contains("query=dark", q);
    }

    [Fact]
    public async Task TvDetay_maplenir()
    {
        var (s, http) = Servis();
        var d = await s.DetayAsync(MedyaTipi.Dizi, 94997);
        var dizi = Assert.IsType<Dizi>(d.Yapim);

        Assert.Equal("House of the Dragon", dizi.Baslik);
        Assert.Equal(3, dizi.SezonSayisi);
        Assert.Equal(26, dizi.ToplamBolum);
        Assert.Equal("S3B8", dizi.SonYayinlananBolum?.Kod);
        Assert.Equal(new DateOnly(2022, 8, 21), dizi.Tarih);
        Assert.Contains(dizi.Turler, t => t.Ad == "Dram");
        Assert.Contains(18, dizi.TurIdleri);
        Assert.Contains(d.Platformlar, p => p.Ad == "HBO Max");
        Assert.Equal(3, d.Oyuncular.Count);
        Assert.Equal(3, d.Oneriler.Count);
        Assert.All(d.Oneriler, y => Assert.IsType<Dizi>(y));
        Assert.Contains("append_to_response=aggregate_credits%2Cwatch%2Fproviders%2Crecommendations%2Csimilar",
            http.Istekler[0].RequestUri!.Query.Replace(",", "%2C").Replace("/", "%2F"));
    }

    [Fact]
    public async Task FilmDetay_sure_ve_TR_platformlari()
    {
        var (s, _) = Servis();
        var d = await s.DetayAsync(MedyaTipi.Film, 27205);
        var film = Assert.IsType<Film>(d.Yapim);

        Assert.Equal("Başlangıç", film.Baslik);
        Assert.Equal(148, film.SureDakika);
        Assert.Equal("2 sa 28 dk", film.SureMetni);
        Assert.Equal(["TV+", "HBO Max"], d.Platformlar.Select(p => p.Ad));
    }

    [Fact]
    public async Task Sezon_yayin_tarihi_bos_string_null_olur()
    {
        var json = SahteHttp.Fixture("tmdb_sezon.json").Replace("\"2022-09-11\"", "\"\"");
        var (s, _) = Servis(r => SahteHttp.Json(json));
        var sezon = await s.SezonAsync(94997, 1);

        Assert.Equal(4, sezon.Bolumler.Count);
        Assert.Null(sezon.Bolumler[3].YayinTarihi);
        Assert.Equal(new DateOnly(2022, 8, 21), sezon.Bolumler[0].YayinTarihi);
        Assert.Equal("Ejderha'nın Varisleri", sezon.Bolumler[0].Ad);
    }

    [Fact]
    public async Task DiziTumSezonlar_sezon0_haric_her_sezonu_ister()
    {
        var (s, http) = Servis();
        var dizi = await s.DiziTumSezonlarAsync(94997);

        Assert.Equal([1, 2, 3], dizi.Sezonlar.Select(x => x.No));
        Assert.All(dizi.Sezonlar, x => Assert.NotEmpty(x.Bolumler));
        Assert.DoesNotContain(http.Istekler, r => r.RequestUri!.AbsolutePath.EndsWith("/season/0"));
    }

    [Fact]
    public async Task Ozet_bos_ise_Ingilizce_istenir()
    {
        var bos = SahteHttp.Fixture("tmdb_film_detay.json");
        var tr = System.Text.Json.Nodes.JsonNode.Parse(bos)!; tr["overview"] = "";
        var en = System.Text.Json.Nodes.JsonNode.Parse(bos)!; en["overview"] = "English overview";
        var (s, http) = Servis(r => SahteHttp.Json(
            (r.RequestUri!.Query.Contains("language=en-US") ? en : tr).ToJsonString()));

        var d = await s.DetayAsync(MedyaTipi.Film, 27205);

        Assert.Equal("English overview", d.Yapim.Ozet);
        Assert.Equal(2, http.Istekler.Count);
    }

    [Fact]
    public async Task Ayni_istek_onbellekten_doner()
    {
        var (s, http) = Servis();
        await s.AraAsync("dark");
        await s.AraAsync("dark");

        Assert.Single(http.Istekler);
    }

    [Fact]
    public async Task Ag_hatasi_anlasilir_PenroseException()
    {
        var (s, _) = Servis(_ => throw new HttpRequestException("bağlanamadı"));
        var ex = await Assert.ThrowsAsync<Penrose.Core.Servisler.PenroseException>(() => s.AraAsync("x"));
        Assert.Contains("TMDB", ex.Message);
    }

    [Fact]
    public void GorselUrl_bicimi()
    {
        var (s, _) = Servis();
        Assert.Equal("https://image.tmdb.org/t/p/w342/a.jpg", s.GorselUrl("/a.jpg", "w342"));
        Assert.Null(s.GorselUrl(null, "w342"));
        Assert.Null(s.GorselUrl("", "w342"));
    }
    [Fact]
    public async Task Bozuk_json_yaniti_PenroseException_olur()
    {
        var (s, _) = Servis(_ => SahteHttp.Json("<html>giriş sayfası</html>"));
        await Assert.ThrowsAsync<Penrose.Core.Servisler.PenroseException>(() => s.TrendlerAsync(null));
    }

}

public class TmdbDiziKadrosuTests
{
    [Fact]
    public async Task Dizi_detayi_tum_sezonlarin_kadrosunu_kullanir()
    {
        var json = SahteHttp.Fixture("tmdb_tv_detay.json").TrimEnd().TrimEnd('}') +
            """
            , "aggregate_credits": { "cast": [
              { "id": 1, "name": "Louis Hofmann", "profile_path": "/a.jpg", "roles": [ { "character": "Jonas Kahnwald" } ] },
              { "id": 2, "name": "Lisa Vicari", "profile_path": null, "roles": [ { "character": "Martha Nielsen" } ] },
              { "id": 3, "name": "Oliver Masucci", "profile_path": null, "roles": [] },
              { "id": 4, "name": "Jördis Triebel", "profile_path": null, "roles": [ { "character": "Katharina" } ] }
            ] } }
            """;
        Uri? istek = null;
        var http = new SahteHttp(r => { istek ??= r.RequestUri; return SahteHttp.Json(json); });
        var s = new TmdbService(new HttpClient(http), new PenroseAyarlari("k", "fb", "https://x/"));

        var d = await s.DetayAsync(MedyaTipi.Dizi, 94997);

        Assert.Equal(4, d.Oyuncular.Count);
        Assert.Equal("Jonas Kahnwald", d.Oyuncular[0].Karakter);
        Assert.Null(d.Oyuncular[2].Karakter);
        Assert.Contains("aggregate_credits", Uri.UnescapeDataString(istek!.Query));
    }
}
