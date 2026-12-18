using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Cached.Tests.Fakes;

public sealed record TimeWithEvaluationCounter : ITime
{
    public TimeWithEvaluationCounter(
        INumber<ushort> hour,
        INumber<ushort> minute,
        INumber<ushort> second,
        INumber<ushort> millisecond,
        INumber<ushort> microsecond,
        INumber<ushort> nanosecond
    )
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
        Microsecond = microsecond;
        Nanosecond = nanosecond;
    }

    public int AccessCounter { get; private set; }

    public INumber<ushort> Hour
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

    public INumber<ushort> Minute
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

    public INumber<ushort> Second
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

    public INumber<ushort> Millisecond
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

    public INumber<ushort> Microsecond
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

    public INumber<ushort> Nanosecond
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }
}
