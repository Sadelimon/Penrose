namespace Penrose.Data.Firebase;

/// <summary>Realtime Database yolları. Dizi anahtarları "tv_" önekli: Firebase sayısal anahtarları diziye çevirmesin.</summary>
public static class FirebaseYollari
{
    public static string Kullanici(string uid) => $"users/{uid}";
    public static string Kutuphane(string uid) => $"{Kullanici(uid)}/library";
    public static string Kayit(string uid, string anahtar) => $"{Kutuphane(uid)}/{anahtar}";
    public static string Bolumler(string uid) => $"{Kullanici(uid)}/episodes";
    public static string DiziAnahtari(int diziId) => $"tv_{diziId}";
    public static string DiziBolumleri(string uid, int diziId) => $"{Bolumler(uid)}/{DiziAnahtari(diziId)}";
    public static string SonKontrol(string uid) => $"{Kullanici(uid)}/meta/lastNewEpisodeCheck";
    public static string Profil(string uid) => $"{Kullanici(uid)}/profile";
}
