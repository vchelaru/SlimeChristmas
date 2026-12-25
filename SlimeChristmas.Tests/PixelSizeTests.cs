using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class PixelSizeTests
{
    [Theory]
    [InlineData(1280, 720, false)]
    [InlineData(1281, 720, true)]
    [InlineData(1280, 719, true)]
    [InlineData(0, 0, false)]
    [InlineData(1280, 0, false)]
    public void NeedsRedraw_OnlyForAnotherSizeThatIsNotEmpty(int width, int height, bool expected) =>
        new PixelSize(width, height).NeedsRedraw(drawn: new PixelSize(1280, 720)).ShouldBe(expected);

    [Fact]
    public void NeedsRedraw_NeverDrawn_ReturnsTrue() =>
        new PixelSize(1280, 720).NeedsRedraw(drawn: null).ShouldBeTrue();
}
