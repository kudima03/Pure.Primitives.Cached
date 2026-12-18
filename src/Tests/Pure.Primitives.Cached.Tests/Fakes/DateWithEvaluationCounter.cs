using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Cached.Tests.Fakes;

public sealed record DateWithEvaluationCounter : IDate
{
    public DateWithEvaluationCounter(
        INumber<ushort> day,
        INumber<ushort> month,
        INumber<ushort> year
    )
    {
        Day = day;
        Month = month;
        Year = year;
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
}
