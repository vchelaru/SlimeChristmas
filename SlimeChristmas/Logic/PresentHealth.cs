namespace SlimeChristmas.Logic;

/// <summary>How much of a present is left. Damage stays when the slime that did it is gone.</summary>
public class PresentHealth
{
    /// <summary>Looks from untouched to nearly gone.</summary>
    public const int Stages = 6;

    /// <summary>0 is untouched, 1 is eaten.</summary>
    public float Damage { get; private set; }

    public bool IsEaten => Damage >= 1f;

    public int Stage => Damage <= 0f ? 0 : Math.Min(Stages - 1, 1 + (int)(Damage * (Stages - 1)));

    /// <summary>One slime chews for <paramref name="seconds"/>, where <paramref name="secondsToEat"/> eats all of it.</summary>
    public void Chew(float seconds, float secondsToEat) => Damage = MathF.Min(1f, Damage + seconds / secondsToEat);
}
