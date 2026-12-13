using Penrose.Core.Models;

namespace Penrose.Core.Takip;

public sealed record DiziIlerlemesi(int Izlenen, int Yayinlanan, int Toplam, Bolum? Siradaki, double Yuzde);
