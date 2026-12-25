using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class FrameSoundTests
{
    [Fact]
    public void Take_SeveralRequested_GivesOnlyTheMostImportant()
    {
        var sound = new FrameSound();
        sound.Request(GameSound.Chomp);
        sound.Request(GameSound.Hit);
        sound.Request(GameSound.Defeat);
        sound.Request(GameSound.Throw);

        sound.Take().ShouldBe(GameSound.Defeat);
        sound.Take().ShouldBeNull();
    }
}
