using System.Numerics;
using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class ReticleLayoutTests
{
    [Theory]
    [InlineData(100f, 15f)] // Plenty of room.
    [InlineData(30f, 10f)] // Shrinks to touch the other one.
    [InlineData(25f, 0f)] // Too close even at the smallest size.
    public void FitRadius_NextToAnother_ShrinksThenDisappears(float distance, float expected) =>
        ReticleLayout.FitRadius(new Vector2(distance, 0f), 15f, 8f, [(Vector2.Zero, 20f)]).ShouldBe(expected);

    [Fact]
    public void FitRadius_NextToOneLeftOut_IgnoresIt() =>
        ReticleLayout.FitRadius(new Vector2(5f, 0f), 15f, 8f, [(Vector2.Zero, 0f)]).ShouldBe(15f);
}
