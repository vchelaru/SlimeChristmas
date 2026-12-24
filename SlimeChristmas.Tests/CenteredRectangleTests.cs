using System.Numerics;
using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class CenteredRectangleTests
{
    [Theory]
    [InlineData(0.5f, 0.5f, true)]
    [InlineData(0.31f, 0.59f, true)]
    [InlineData(0.29f, 0.5f, false)]
    [InlineData(0.71f, 0.5f, false)]
    [InlineData(0.5f, 0.39f, false)]
    [InlineData(0.5f, 0.61f, false)]
    public void Contains_OnlyInsideOnBothAxes(float x, float y, bool expected) =>
        new CenteredRectangle(0.4f, 0.2f).Contains(new Vector2(x, y)).ShouldBe(expected);
}
