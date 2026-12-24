namespace SlimeChristmas.Logic;

/// <summary>Gives each newcomer the lowest free seat, which it keeps until it leaves.</summary>
public class SeatAssigner<T>(int count) where T : class
{
    private readonly T?[] _seats = new T?[count];

    public T? this[int seat] => _seats[seat];

    /// <returns>The seat, or -1 when all are taken.</returns>
    public int Add(T newcomer)
    {
        int seat = Array.IndexOf(_seats, null);
        if (seat >= 0) _seats[seat] = newcomer;
        return seat;
    }

    public void RemoveWhere(Predicate<T> hasLeft)
    {
        for (int i = 0; i < _seats.Length; i++)
        {
            if (_seats[i] is { } occupant && hasLeft(occupant)) _seats[i] = null;
        }
    }
}
