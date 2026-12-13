namespace Penrose.Tests;

public class SmokeTests
{
    [Fact]
    public void Core_ve_Data_yuklenir()
    {
        Assert.NotNull(typeof(Penrose.Core.CoreAssembly).Assembly);
        Assert.NotNull(typeof(Penrose.Data.DataAssembly).Assembly);
    }
}
