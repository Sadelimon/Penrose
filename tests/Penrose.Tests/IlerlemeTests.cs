using Penrose.Core.Models;
using Penrose.Core.Takip;
using static Penrose.Tests.TestVerisi;

namespace Penrose.Tests;

public class IlerlemeTests
{
    private static List<Sezon> OrnekDizi() =>
    [
        S(0, Yayinda(0, 1), Yayinda(0, 2)),
        S(1, Yayinda(1, 1), Yayinda(1, 2), Yayinda(1, 3)),
        S(2, Yayinda(2, 1), B(2, 2, Bugun.AddDays(10)), B(2, 3, null)),
    ];

    [Fact]
    public void Hesapla_sezon0_ve_yayinlanmamislari_saymaz()
    {
        var sonuc = IlerlemeHesaplayici.Hesapla(OrnekDizi(), Izlenen((1, 1), (1, 2), (0, 1)), Bugun);

        Assert.Equal(2, sonuc.Izlenen);
        Assert.Equal(4, sonuc.Yayinlanan);
        Assert.Equal(6, sonuc.Toplam);
        Assert.Equal("S1B3", sonuc.Siradaki?.Kod);
        Assert.Equal(50, sonuc.Yuzde);
    }

    [Fact]
    public void Hesapla_hepsi_izlendiyse_siradaki_null_yuzde_100()
    {
        var sonuc = IlerlemeHesaplayici.Hesapla(OrnekDizi(), Izlenen((1, 1), (1, 2), (1, 3), (2, 1)), Bugun);

        Assert.Null(sonuc.Siradaki);
        Assert.Equal(100, sonuc.Yuzde);
    }

    [Fact]
    public void Hesapla_bos_dizi_yuzde_0()
    {
        var sonuc = IlerlemeHesaplayici.Hesapla([], Izlenen(), Bugun);

        Assert.Equal(0, sonuc.Yuzde);
        Assert.Equal(0, sonuc.Yayinlanan);
        Assert.Null(sonuc.Siradaki);
    }

    [Fact]
    public void Siradaki_ilk_izlenmemis_yayinlanmis_bolumdur_aradaki_bosluk_dahil()
    {
        var sonuc = IlerlemeHesaplayici.Hesapla(OrnekDizi(), Izlenen((1, 1), (1, 3)), Bugun);

        Assert.Equal("S1B2", sonuc.Siradaki?.Kod);
    }

    [Fact]
    public void BurayaKadar_S2B1_hedefi_S1_tumu_ve_S2B1_dondurur()
    {
        var sonuc = IlerlemeHesaplayici.BurayaKadar(OrnekDizi(), new BolumAnahtari(2, 1), Bugun);

        Assert.Equal(Izlenen((1, 1), (1, 2), (1, 3), (2, 1)), sonuc.ToHashSet());
    }

    [Fact]
    public void BurayaKadar_yayinlanmamis_hedefte_yalniz_yayinlanmislar()
    {
        var sonuc = IlerlemeHesaplayici.BurayaKadar(OrnekDizi(), new BolumAnahtari(2, 3), Bugun);

        Assert.Equal(Izlenen((1, 1), (1, 2), (1, 3), (2, 1)), sonuc.ToHashSet());
    }

    [Fact]
    public void BurayaKadar_geri_alinca_sonraki_izlenenler_kaldirilir()
    {
        var sonuc = IlerlemeHesaplayici.BurayaKadarDegisikligi(
            OrnekDizi(), new BolumAnahtari(1, 1), Izlenen((1, 1), (1, 2), (1, 3), (2, 1)), Bugun);

        Assert.Empty(sonuc.Isaretle);
        Assert.Equal(Izlenen((1, 2), (1, 3), (2, 1)), sonuc.Kaldir.ToHashSet());
    }

    [Fact]
    public void BurayaKadar_yalniz_eksikleri_isaretler_eski_tarihler_korunur()
    {
        var sonuc = IlerlemeHesaplayici.BurayaKadarDegisikligi(
            OrnekDizi(), new BolumAnahtari(1, 3), Izlenen((1, 1), (2, 1)), Bugun);

        Assert.Equal(Izlenen((1, 2), (1, 3)), sonuc.Isaretle.ToHashSet());
        Assert.Equal(Izlenen((2, 1)), sonuc.Kaldir.ToHashSet());
    }

    [Fact]
    public void BurayaKadar_ozel_bolumlere_dokunmaz()
    {
        var sonuc = IlerlemeHesaplayici.BurayaKadarDegisikligi(
            OrnekDizi(), new BolumAnahtari(1, 1), Izlenen((0, 2), (1, 1)), Bugun);

        Assert.Empty(sonuc.Isaretle);
        Assert.Empty(sonuc.Kaldir);
    }

    [Theory]
    [InlineData(null, true, false, IzlemeDurumu.Izleniyor)]
    [InlineData(IzlemeDurumu.Izlenecek, true, false, IzlemeDurumu.Izleniyor)]
    [InlineData(IzlemeDurumu.Bitti, false, true, IzlemeDurumu.Izleniyor)]
    [InlineData(IzlemeDurumu.Bitti, true, false, IzlemeDurumu.Bitti)]
    [InlineData(IzlemeDurumu.Birakildi, false, true, IzlemeDurumu.Birakildi)]
    [InlineData(null, false, true, null)]
    public void BolumDegisince_dizi_durumu(IzlemeDurumu? once, bool isaretlendi, bool kaldirildi, IzlemeDurumu? beklenen) =>
        Assert.Equal(beklenen, IlerlemeHesaplayici.DurumuGuncelle(once, isaretlendi, kaldirildi));

    [Fact]
    public void Kayit_kopyasi_asil_kaydi_degistirmez()
    {
        var asil = new KutuphaneKaydi { TmdbId = 1, Tip = MedyaTipi.Dizi, Puan = 8, TurIdleri = [18] };
        var kopya = asil.Kopya();
        kopya.Puan = 3;
        kopya.TurIdleri.Add(35);

        Assert.Equal(8, asil.Puan);
        Assert.Equal([18], asil.TurIdleri);
        Assert.Equal(asil.Anahtar, kopya.Anahtar);
    }

    [Fact]
    public void SezonunTumu_yalniz_yayinlanmislari_dondurur()
    {
        var sonuc = IlerlemeHesaplayici.SezonunTumu(OrnekDizi()[2], Bugun);

        Assert.Equal(Izlenen((2, 1)), sonuc.ToHashSet());
    }

    [Fact]
    public void Bolum_yayin_tarihi_null_ise_yayinlanmamistir()
    {
        Assert.False(B(1, 1, null).YayinlandiMi(Bugun));
        Assert.True(B(1, 1, Bugun).YayinlandiMi(Bugun));
    }
}
