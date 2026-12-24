using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class SeatAssignerTests
{
    [Fact]
    public void Add_AfterFirstLeft_TakesItsSeatAndOthersStay()
    {
        var seats = new SeatAssigner<string>(3);
        seats.Add("ann").ShouldBe(0);
        seats.Add("bob").ShouldBe(1);

        seats.RemoveWhere(name => name == "ann");

        seats[1].ShouldBe("bob");
        seats.Add("cat").ShouldBe(0);
        seats.Add("dan").ShouldBe(2);
        seats.Add("eve").ShouldBe(-1);
    }
}
