namespace Penrose.Core.Models;

public sealed record Tur(int Id, string Ad);

public sealed record Oyuncu(int Id, string Ad, string? Karakter, string? ProfilYolu);

public sealed record Platform(int Id, string Ad, string? LogoYolu);

public sealed record YapimDetay(
    Yapim Yapim,
    IReadOnlyList<Oyuncu> Oyuncular,
    IReadOnlyList<Platform> Platformlar,
    IReadOnlyList<Yapim> Oneriler,
    IReadOnlyList<Yapim> Benzerler);
