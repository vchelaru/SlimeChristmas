namespace SlimeChristmas.Logic;

/// <summary>How much of a present is left. Damage stays when the slime that did it is gone.</summary>
public class PresentHealth
{
    /// <summary>Looks from untouched to nearly gone. The first damaged one only loses its bow and gets nibbled.</summary>
    public const int Stages = 7;

    private const float NibbledDamage = 1f / (Stages - 1);

    /// <summary>0 is untouched, 1 is eaten.</summary>
    public float Damage { get; private set; }

    public bool IsEaten => Damage >= 1f;

    public int Stage => Damage <= 0f ? 0 : Math.Min(Stages - 1, 1 + (int)(Damage * (Stages - 1)));

    /// <summary>Where a slime sits, relative to the height of an untouched present's front.</summary>
    public float SeatHeight
    {
        get
        {
            float bitten = 1f - 0.6f * Damage;
            // While the lid is on, it sits at the back of it and sinks in as the lid gives way.
            return bitten + 0.25f * MathF.Max(0f, 1f - Damage / NibbledDamage);
        }
    }

    /// <summary>One slime chews for <paramref name="seconds"/>, where <paramref name="secondsToEat"/> eats all of it.</summary>
    public void Chew(float seconds, float secondsToEat) => Damage = MathF.Min(1f, Damage + seconds / secondsToEat);
}
