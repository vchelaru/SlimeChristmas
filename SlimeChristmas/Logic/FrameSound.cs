namespace SlimeChristmas.Logic;

/// <summary>From least to most important.</summary>
public enum GameSound { Chomp, Throw, Hit, Defeat, PowerUp }

/// <summary>Picks the most important sound of each frame, so that several at once don't get loud.</summary>
public class FrameSound
{
    private GameSound? _chosen;

    public void Request(GameSound sound)
    {
        if (_chosen == null || sound > _chosen) _chosen = sound;
    }

    /// <summary>The sound to play this frame, if any. Starts over for the next frame.</summary>
    public GameSound? Take()
    {
        var chosen = _chosen;
        _chosen = null;
        return chosen;
    }
}
