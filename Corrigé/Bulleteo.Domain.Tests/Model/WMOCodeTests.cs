using Bulleteo.Domain.Model.ValueObjects;

namespace Bulleteo.Domain.Tests.Model;

public class WMOCodeTests
{
    [Fact]
    public void ShouldNotInstanciateWithBadValues()
    {
        Assert.Throws<ArgumentException>(() => new WMOCode(5));
    }

    [Fact]
    public void ShouldStringify()
    {
        WMOCode code = new(71);

        var expectedString = "Chutes de neige légères";

        Assert.Equal(expectedString, code.ToString());
    }

    [Fact]
    public void ShouldSetProperties()
    {
        WMOCode code = new(99);

        var expectedImageKey = "tempete";
        var expectedDescription = "Orage avec grêle forte";

        Assert.Equal(expectedImageKey, code.ImageKey);
        Assert.Equal(expectedDescription, code.Description);
    }
}
