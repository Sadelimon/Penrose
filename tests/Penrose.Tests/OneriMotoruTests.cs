using Penrose.Core.Models;
using Penrose.Core.Oneriler;

namespace Penrose.Tests;

public class OneriMotoruTests
{
    private static Film F(int id, string ad, double puan = 7, int oy = 1000, params int[] turler) =>
        new() { TmdbId = id, Baslik = ad, TmdbPuani = puan, OySayisi = oy, TurIdleri = turler };

    private static Dizi D(int id, string ad, double puan = 7, int oy = 1000, params int[] turler) =>
        new() { TmdbId = id, Baslik = ad, TmdbPuani = puan, OySayisi = oy, TurIdleri = turler };

    private static KutuphaneKaydi K(Yapim y, IzlemeDurumu? durum = null, int? puan = null, bool favori = false, long guncel = 0)
    {
        var k = KutuphaneKaydi.Olustur(y, guncel);
        k.Durum = durum; k.Puan = puan; k.Favori = favori;
        return k;
    }

    private static readonly IReadOnlyDictionary<int, string> TurAdlari =
        new Dictionary<int, string> { [9648] = "Gizem", [18] = "Dram", [35] = "Komedi" };

    private static OneriGirdisi Girdi(IReadOnlyList<KutuphaneKaydi> kutuphane,
        Dictionary<string, IReadOnlyList<Yapim>> adaylar, IReadOnlyList<Yapim>? populer = null) =>
        new(kutuphane, adaylar, populer ?? [], TurAdlari);

    [Fact]
    public void Kutuphanedekiler_onerilmez()
    {
        var dark = D(1, "Dark"); var mevcut = D(2, "Mevcut");
        var kut = new[] { K(dark, IzlemeDurumu.Bitti, 9), K(mevcut, IzlemeDurumu.Izlenecek) };
        var sonuc = OneriMotoru.Hesapla(Girdi(kut, new() { [dark.Anahtar] = [mevcut, D(3, "Yeni")] }));

        Assert.DoesNotContain(sonuc, o => o.Yapim.Anahtar == mevcut.Anahtar);
        Assert.Contains(sonuc, o => o.Yapim.TmdbId == 3);
    }

    [Fact]
    public void Birden_cok_tohumdan_gelen_aday_one_cikar()
    {
        var a = D(1, "A"); var b = D(2, "B");
        var ortak = D(10, "Ortak", 6, 100); var tek = D(11, "Tek", 9, 100000);
        var kut = new[] { K(a, IzlemeDurumu.Bitti, 8), K(b, IzlemeDurumu.Bitti, 8) };
        var sonuc = OneriMotoru.Hesapla(Girdi(kut, new() { [a.Anahtar] = [ortak, tek], [b.Anahtar] = [ortak] }));

        Assert.Equal(10, sonuc[0].Yapim.TmdbId);
    }

    [Fact]
    public void Gerekce_en_cok_katki_veren_tohumdur()
    {
        var dark = D(1, "Dark"); var zayif = D(2, "Zayıf");
        var aday = D(10, "Aday");
        var kut = new[] { K(dark, IzlemeDurumu.Bitti, 10), K(zayif, IzlemeDurumu.Izleniyor, 7) };
        var sonuc = OneriMotoru.Hesapla(Girdi(kut, new() { [dark.Anahtar] = [aday], [zayif.Anahtar] = [aday] }));

        Assert.Equal("Dark'ı sevdiğin için", sonuc.Single().Gerekce);
    }

    [Fact]
    public void Bos_kutuphane_populer_yedek_ve_gerekce()
    {
        var sonuc = OneriMotoru.Hesapla(Girdi([], [], [F(1, "Pop", 8), F(2, "Pop2", 6)]));

        Assert.Equal(2, sonuc.Count);
        Assert.All(sonuc, o => Assert.Equal("Şu sıralar popüler", o.Gerekce));
        Assert.Equal(1, sonuc[0].Yapim.TmdbId);
    }

    [Fact]
    public void Birakilan_tohum_olmaz()
    {
        var birakilan = D(1, "Bırakılan"); var iyi = D(2, "İyi");
        var tohumlar = OneriMotoru.TohumlariSec([K(birakilan, IzlemeDurumu.Birakildi, 9), K(iyi, IzlemeDurumu.Bitti, 8)]);

        Assert.Equal([iyi.Anahtar], tohumlar.Select(t => t.Anahtar));
    }

    [Fact]
    public void Tohum_yoksa_izlenenler_tohum_olur_en_fazla_sinirla()
    {
        var kut = Enumerable.Range(1, 12).Select(i => K(D(i, $"D{i}"), IzlemeDurumu.Izleniyor, guncel: i)).ToList();
        var tohumlar = OneriMotoru.TohumlariSec(kut, 8);

        Assert.Equal(8, tohumlar.Count);
        Assert.Equal(12, tohumlar[0].TmdbId);
    }

    [Fact]
    public void Adet_siniri_uygulanir()
    {
        var t = D(1, "T");
        var adaylar = Enumerable.Range(10, 50).Select(i => (Yapim)D(i, $"A{i}")).ToList();
        var sonuc = OneriMotoru.Hesapla(Girdi([K(t, IzlemeDurumu.Bitti, 9)], new() { [t.Anahtar] = adaylar }), 30);

        Assert.Equal(30, sonuc.Count);
    }

    [Fact]
    public void Ayni_id_film_ve_dizi_ayri_degerlendirilir()
    {
        var t = D(1, "T"); var izlenmisFilm = F(500, "Film");
        var kut = new[] { K(t, IzlemeDurumu.Bitti, 9), K(izlenmisFilm, IzlemeDurumu.Izlendi) };
        var sonuc = OneriMotoru.Hesapla(Girdi(kut, new() { [t.Anahtar] = [D(500, "Aynı id dizi")] }));

        Assert.Contains(sonuc, o => o.Yapim.Anahtar == "tv_500");
    }

    [Fact]
    public void Ayni_aday_bir_kez_listelenir()
    {
        var a = D(1, "A"); var b = D(2, "B"); var ortak = D(10, "Ortak");
        var kut = new[] { K(a, IzlemeDurumu.Bitti, 8), K(b, IzlemeDurumu.Bitti, 8) };
        var sonuc = OneriMotoru.Hesapla(Girdi(kut, new() { [a.Anahtar] = [ortak], [b.Anahtar] = [ortak] }));

        Assert.Single(sonuc);
    }

    [Fact]
    public void Tur_uyumu_esitlikte_sevilen_turu_one_alir()
    {
        var t = D(1, "T", turler: 9648);
        var gizem = D(10, "Gizem", turler: 9648); var komedi = D(11, "Komedi", turler: 35);
        var sonuc = OneriMotoru.Hesapla(Girdi([K(t, IzlemeDurumu.Bitti, 9)], new() { [t.Anahtar] = [komedi, gizem] }));

        Assert.Equal(10, sonuc[0].Yapim.TmdbId);
    }
}
