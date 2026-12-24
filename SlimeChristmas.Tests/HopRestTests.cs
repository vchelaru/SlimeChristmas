using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class HopRestTests
{
    [Theory]
    [InlineData(200f, 1f)]
    [InlineData(-900f, 1.5f)]
    [InlineData(-2000f, 2f)]
    [InlineData(-2500f, 2f)]
    public void GetSeconds_GrowsEvenlyWithDistance(float z, float expected) =>
        HopRest.GetSeconds(z, nearZ: 200f, farZ: -2000f, nearSeconds: 1f, farSeconds: 2f).ShouldBe(expected, 0.001f);
}
