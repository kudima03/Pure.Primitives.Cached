using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Cached.Date;

public sealed record CachedDate : IDate
{
    private readonly Lazy<(
        INumber<ushort> Day,
        INumber<ushort> Month,
        INumber<ushort> Year
    )> _lazyValue;

    public CachedDate(IDate value)
        : this(
            new Lazy<(INumber<ushort> Day, INumber<ushort> Month, INumber<ushort> Year)>(
                () =>
                    (
                        new UShort(value.Day.NumberValue),
                        new UShort(value.Month.NumberValue),
                        new UShort(value.Year.NumberValue)
                    ),
                LazyThreadSafetyMode.ExecutionAndPublication
            )
        )
    { }

    private CachedDate(
        Lazy<(INumber<ushort> Day, INumber<ushort> Month, INumber<ushort> Year)> lazyValue
    )
    {
        _lazyValue = lazyValue;
    }

    public INumber<ushort> Day => _lazyValue.Value.Day;

    public INumber<ushort> Month => _lazyValue.Value.Month;

    public INumber<ushort> Year => _lazyValue.Value.Year;

    public bool Equals(CachedDate? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
