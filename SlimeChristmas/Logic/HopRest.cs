namespace SlimeChristmas.Logic;

/// <summary>How long a slime rests between hops: shorter the closer it is.</summary>
public static class HopRest
{
    public static float GetSeconds(float z, float nearZ, float farZ, float nearSeconds, float farSeconds)
    {
        float farness = Math.Clamp((nearZ - z) / (nearZ - farZ), 0f, 1f);
        return nearSeconds + (farSeconds - nearSeconds) * farness;
    }
}
