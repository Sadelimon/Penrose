using Penrose.Core.Metin;
using Penrose.Core.Models;

namespace Penrose.Core.Oneriler;

/// <summary>
/// Kullanıcının kütüphanesinden "tohum" yapımlar seçer, bunların TMDB önerilerini/benzerlerini
/// puanlayıp gerekçeli bir öneri listesi üretir. Ağ çağrısı yapmaz; adaylar girdi olarak gelir.
/// </summary>
public static class OneriMotoru
{
    private const double TohumAgirligi = 2.0, TurAgirligi = 1.0, KaliteAgirligi = 0.5;
    private const double PuansizTohum = 0.6, PuansizTur = 0.5;
    public const string PopulerGerekce = "Şu sıralar popüler";

    public static IReadOnlyList<KutuphaneKaydi> TohumlariSec(IReadOnlyList<KutuphaneKaydi> kutuphane, int enFazla = 8)
    {
        var adaylar = kutuphane.Where(k => k.Durum != IzlemeDurumu.Birakildi).ToList();
        var sevilenler = adaylar
            .Where(k => k.Puan >= 7 || k.Favori)
            .OrderByDescending(k => k.Puan ?? 0).ThenByDescending(k => k.Guncellenme)
            .ToList();
        if (sevilenler.Count > 0) return sevilenler.Take(enFazla).ToList();

        return adaylar
            .Where(k => k.Durum is IzlemeDurumu.Izlendi or IzlemeDurumu.Izleniyor or IzlemeDurumu.Bitti)
            .OrderByDescending(k => k.Guncellenme)
            .Take(enFazla)
            .ToList();
    }

    public static IReadOnlyList<Oneri> Hesapla(OneriGirdisi girdi, int adet = 30)
    {
        var tohumlar = TohumlariSec(girdi.Kutuphane);
        var kutuphanede = girdi.Kutuphane.Select(k => k.Anahtar).ToHashSet();

        if (tohumlar.Count == 0)
        {
            return girdi.PopulerYedek
                .Where(y => !kutuphanede.Contains(y.Anahtar))
                .DistinctBy(y => y.Anahtar)
                .Select(y => new Oneri(y, Kalite(y), PopulerGerekce))
                .OrderByDescending(o => o.Skor)
                .Take(adet)
                .ToList();
        }

        var turAgirliklari = TurAgirliklari(girdi.Kutuphane);
        var adaylar = new Dictionary<string, (Yapim Yapim, Dictionary<KutuphaneKaydi, double> Katkilar)>();
        foreach (var tohum in tohumlar)
        {
            if (!girdi.TohumAdaylari.TryGetValue(tohum.Anahtar, out var liste)) continue;
            var katki = tohum.Puan is { } p ? p / 10.0 : PuansizTohum;
            foreach (var y in liste.DistinctBy(y => y.Anahtar))
            {
                if (kutuphanede.Contains(y.Anahtar)) continue;
                if (!adaylar.TryGetValue(y.Anahtar, out var a))
                    adaylar[y.Anahtar] = a = (y, new Dictionary<KutuphaneKaydi, double>());
                a.Katkilar[tohum] = katki;
            }
        }

        return adaylar.Values
            .Select(a =>
            {
                var tohumKatkisi = a.Katkilar.Values.Sum();
                var turUyumu = TurUyumu(a.Yapim, turAgirliklari);
                var skor = TohumAgirligi * tohumKatkisi + TurAgirligi * turUyumu + KaliteAgirligi * Kalite(a.Yapim);
                return new Oneri(a.Yapim, skor, Gerekce(a.Katkilar, a.Yapim, turAgirliklari, girdi.TurAdlari));
            })
            .OrderByDescending(o => o.Skor)
            .Take(adet)
            .ToList();
    }

    private static double Kalite(Yapim y) =>
        y.TmdbPuani / 10.0 * Math.Min(1, Math.Log10(1 + y.OySayisi) / 3);

    private static Dictionary<int, double> TurAgirliklari(IReadOnlyList<KutuphaneKaydi> kutuphane)
    {
        var agirlik = new Dictionary<int, double>();
        foreach (var k in kutuphane.Where(k => k.Durum != IzlemeDurumu.Birakildi))
            foreach (var t in k.TurIdleri)
                agirlik[t] = agirlik.GetValueOrDefault(t) + (k.Puan is { } p ? p / 10.0 : PuansizTur);

        var enBuyuk = agirlik.Count == 0 ? 1 : agirlik.Values.Max();
        return agirlik.ToDictionary(x => x.Key, x => x.Value / enBuyuk);
    }

    private static double TurUyumu(Yapim y, IReadOnlyDictionary<int, double> agirliklar) =>
        y.TurIdleri.Count == 0 ? 0 : y.TurIdleri.Sum(t => agirliklar.GetValueOrDefault(t)) / y.TurIdleri.Count;

    private static string Gerekce(Dictionary<KutuphaneKaydi, double> katkilar, Yapim y,
        IReadOnlyDictionary<int, double> turAgirliklari, IReadOnlyDictionary<int, string> turAdlari)
    {
        if (katkilar.Count > 0)
        {
            var enIyi = katkilar.OrderByDescending(x => x.Value).ThenByDescending(x => x.Key.Guncellenme).First().Key;
            return $"{TurkceEk.Belirtme(enIyi.Baslik)} sevdiğin için";
        }

        var tur = y.TurIdleri.OrderByDescending(t => turAgirliklari.GetValueOrDefault(t))
            .Select(t => turAdlari.GetValueOrDefault(t)).FirstOrDefault(a => a is not null);
        return tur is null ? PopulerGerekce : $"{tur} türünü sevdiğin için";
    }
}
