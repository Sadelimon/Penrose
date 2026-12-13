namespace Penrose.Core.Servisler;

/// <summary>Kullanıcıya gösterilebilecek Türkçe mesaj taşıyan hata.</summary>
public sealed class PenroseException(string kullaniciMesaji, Exception? ic = null)
    : Exception(kullaniciMesaji, ic)
{
    public string KullaniciMesaji => Message;
}
