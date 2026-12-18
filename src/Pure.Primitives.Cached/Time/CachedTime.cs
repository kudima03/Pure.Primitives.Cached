using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Number;

namespace Pure.Primitives.Cached.Time;

public sealed record CachedTime : ITime
{
    private readonly Lazy<(
        INumber<ushort> Hour,
        INumber<ushort> Minute,
        INumber<ushort> Second,
        INumber<ushort> Millisecond,
        INumber<ushort> Microsecond,
        INumber<ushort> Nanosecond
    )> _lazyValue;

    public CachedTime(ITime value)
        : this(
            new Lazy<(
                INumber<ushort> Hour,
                INumber<ushort> Minute,
                INumber<ushort> Second,
                INumber<ushort> Millisecond,
                INumber<ushort> Microsecond,
                INumber<ushort> Nanosecond
            )>(
                () =>
                    (
                        new UShort(value.Hour.NumberValue),
                        new UShort(value.Minute.NumberValue),
                        new UShort(value.Second.NumberValue),
                        new UShort(value.Millisecond.NumberValue),
                        new UShort(value.Microsecond.NumberValue),
                        new UShort(value.Nanosecond.NumberValue)
                    ),
                LazyThreadSafetyMode.ExecutionAndPublication
            )
        )
    { }

    private CachedTime(
        Lazy<(
            INumber<ushort> Hour,
            INumber<ushort> Minute,
            INumber<ushort> Second,
            INumber<ushort> Millisecond,
            INumber<ushort> Microsecond,
            INumber<ushort> Nanosecond
        )> lazyValue
    )
    {
        _lazyValue = lazyValue;
    }

    public INumber<ushort> Hour => _lazyValue.Value.Hour;

    public INumber<ushort> Minute => _lazyValue.Value.Minute;

    public INumber<ushort> Second => _lazyValue.Value.Second;

    public INumber<ushort> Millisecond => _lazyValue.Value.Millisecond;

    public INumber<ushort> Microsecond => _lazyValue.Value.Microsecond;

    public INumber<ushort> Nanosecond => _lazyValue.Value.Nanosecond;

    public bool Equals(CachedTime? other)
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
