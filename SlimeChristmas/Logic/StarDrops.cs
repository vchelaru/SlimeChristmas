namespace SlimeChristmas.Logic;

/// <summary>
/// Decides which defeated slimes drop a star. The longer ago the last slime was defeated, the likelier it is,
/// so stars come equally often on average however fast slimes are defeated.
/// </summary>
public class StarDrops
{
    private float _secondsSinceDefeat;

    public void Update(float seconds) => _secondsSinceDefeat += seconds;

    /// <summary>Call for every defeated slime.</summary>
    /// <param name="averageSeconds">The average time between two stars.</param>
    /// <param name="roll">Random, from 0 to 1.</param>
    public bool ShouldDrop(float averageSeconds, double roll)
    {
        float chance = _secondsSinceDefeat / averageSeconds;
        _secondsSinceDefeat = 0f;
        return roll < chance;
    }
}
