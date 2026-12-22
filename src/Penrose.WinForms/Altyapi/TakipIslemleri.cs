using DevExpress.XtraEditors;
using Penrose.Core.Models;
using Penrose.Core.Servisler;
using Penrose.Data.Takip;

namespace Penrose.WinForms.Altyapi;

/// <summary>"✓ İzledim" akışı: sıradakini işaretle, yeni bölüm listesini ve kaydı güncelle (İzlenecek → İzleniyor).</summary>
public sealed class TakipIslemleri(TakipServisi takip, UygulamaDurumu durum)
{
    public static DateOnly Bugun => DateOnly.FromDateTime(DateTime.Now);

    /// <returns>Güncel takip; hata olursa kullanıcıya gösterilir ve null döner.</returns>
    public async Task<DiziTakip?> SiradakiniIzleAsync(DiziTakip d, IWin32Window? sahip)
    {
        try
        {
            var yeni = await takip.SiradakiniIzleAsync(d, Bugun);
            durum.BolumlerDegisti(d.Dizi.TmdbId, yeni.Izlenenler);
            var kayit = (durum.Bul(d.Kayit.Anahtar) ?? d.Kayit).Kopya();
            if (kayit.Durum is null or IzlemeDurumu.Izlenecek) kayit.Durum = IzlemeDurumu.Izleniyor;
            await durum.KaydetAsync(kayit);   // Guncellenme tazelenir (sıralama için)
            return yeni with { Kayit = kayit };
        }
        catch (PenroseException ex)
        {
            XtraMessageBox.Show(sahip, ex.Message, "Penrose", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
    }
}
