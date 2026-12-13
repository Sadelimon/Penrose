namespace Penrose.Core.Metin;

public static class SureBicimi
{
    /// <summary>"3 gün 4 sa", "5 sa 20 dk", "45 dk" — en büyük iki birim; gün varsa dakika yazılmaz.</summary>
    public static string Uzun(int dakika)
    {
        if (dakika <= 0) return "0 dk";
        var gun = dakika / 1440;
        var saat = dakika % 1440 / 60;
        var dk = dakika % 60;
        var parcalar = gun > 0
            ? new[] { $"{gun} gün", saat > 0 ? $"{saat} sa" : null }
            : new[] { saat > 0 ? $"{saat} sa" : null, dk > 0 ? $"{dk} dk" : null };
        return string.Join(" ", parcalar.Where(p => p is not null));
    }
}
