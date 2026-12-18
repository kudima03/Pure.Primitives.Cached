using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Cached.Tests.Fakes;

public sealed record DateTimeWithEvaluationCounter : IDateTime
{
    public DateTimeWithEvaluationCounter(
        INumber<ushort> day,
        INumber<ushort> month,
        INumber<ushort> year,
        INumber<ushort> hour,
        INumber<ushort> minute,
        INumber<ushort> second,
        INumber<ushort> millisecond,
        INumber<ushort> microsecond,
        INumber<ushort> nanosecond
    )
    {
        Day = day;
        Month = month;
        Year = year;
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
        Microsecond = microsecond;
        Nanosecond = nanosecond;
    }

    public int AccessCounter { get; private set; }

    public INumber<ushort> Day
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

    public INumber<ushort> Month
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

    public INumber<ushort> Year
    {
        get
        {
            AccessCounter++;
            return field;
        }
    }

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
