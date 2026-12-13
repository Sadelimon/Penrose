using Penrose.Core.Metin;

namespace Penrose.Tests;

public class SureBicimiTests
{
    [Theory]
    [InlineData(0, "0 dk")]
    [InlineData(45, "45 dk")]
    [InlineData(60, "1 sa")]
    [InlineData(320, "5 sa 20 dk")]
    [InlineData(1440, "1 gün")]
    [InlineData(4560, "3 gün 4 sa")]
    public void Dakikayi_okunur_sureye_cevirir(int dakika, string beklenen) =>
        Assert.Equal(beklenen, SureBicimi.Uzun(dakika));
}
