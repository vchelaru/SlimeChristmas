namespace SlimeChristmas.Logic;

public static class BestTimes
{
    public const int Count = 5;

    /// <summary>Adds a time to a longest-first list. Returns its index, or -1 if it didn't make the list.</summary>
    public static int Insert(List<float> times, float seconds)
    {
        int index = times.FindIndex(t => seconds > t);
        if (index < 0) index = times.Count;
        if (index >= Count) return -1;
        times.Insert(index, seconds);
        if (times.Count > Count) times.RemoveAt(Count);
        return index;
    }

    public static string Format(float seconds) => $"{(int)seconds / 60}:{MathF.Floor(seconds % 60f * 10f) / 10f:00.0}";
}
