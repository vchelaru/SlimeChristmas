using System.Numerics;

namespace SlimeChristmas.Entities;

/// <summary>Something that snowballs hit.</summary>
public interface ISnowballTarget
{
    bool CanBeHit { get; }
    float HitRadius { get; }
    Vector3 Center { get; }

    /// <summary>Where <see cref="Center"/> was a frame ago.</summary>
    Vector3 PreviousCenter { get; }

    /// <summary>Where <see cref="Center"/> will be, if nothing hits it.</summary>
    Vector3 CenterAfter(float seconds);

    /// <summary>The middle of it as drawn.</summary>
    Vector3 VisibleCenter { get; }

    /// <summary>The radius of a circle around it as drawn.</summary>
    float VisibleRadius { get; }
}
