using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Cached.Tests.Fakes;
using Pure.Primitives.Cached.Time;
using Pure.Primitives.Number;
using Pure.Primitives.Time;

namespace Pure.Primitives.Cached.Tests.Time;

using Time = Primitives.Time.Time;

public sealed record CachedTimeTests
{
    [Fact]
    public void UnderlyingValueIsCached()
    {
        NumberWithEvaluationCounter<ushort> underlyingHour =
            new NumberWithEvaluationCounter<ushort>(1);
        NumberWithEvaluationCounter<ushort> underlyingMinute =
            new NumberWithEvaluationCounter<ushort>(2);
        NumberWithEvaluationCounter<ushort> underlyingSecond =
            new NumberWithEvaluationCounter<ushort>(3);
        NumberWithEvaluationCounter<ushort> underlyingMillisecond =
            new NumberWithEvaluationCounter<ushort>(4);
        NumberWithEvaluationCounter<ushort> underlyingMicrosecond =
            new NumberWithEvaluationCounter<ushort>(5);
        NumberWithEvaluationCounter<ushort> underlyingNanosecond =
            new NumberWithEvaluationCounter<ushort>(6);
        ITime cached = new CachedTime(
            new Time(
                underlyingHour,
                underlyingMinute,
                underlyingSecond,
                underlyingMillisecond,
                underlyingMicrosecond,
                underlyingNanosecond
            )
        );

        foreach (int i in Enumerable.Range(0, 100))
        {
            _ = cached.Hour.NumberValue;
            _ = cached.Minute.NumberValue;
            _ = cached.Second.NumberValue;
            _ = cached.Millisecond.NumberValue;
            _ = cached.Microsecond.NumberValue;
            _ = cached.Nanosecond.NumberValue;
        }

        Assert.True(
            new[]
            {
                underlyingHour,
                underlyingMinute,
                underlyingSecond,
                underlyingMillisecond,
                underlyingMicrosecond,
                underlyingNanosecond,
            }.All(x => x.AccessCounter == 2)
        );
    }

    [Fact]
    public void ReturnsUnderlyingValues()
    {
        ITime cached = new CachedTime(
            new TimeWithEvaluationCounter(
                new UShort(12),
                new UShort(3),
                new UShort(4),
                new UShort(5),
                new UShort(6),
                new UShort(7)
            )
        );

        Assert.Equal(12, cached.Hour.NumberValue);
        Assert.Equal(3, cached.Minute.NumberValue);
        Assert.Equal(4, cached.Second.NumberValue);
        Assert.Equal(5, cached.Millisecond.NumberValue);
        Assert.Equal(6, cached.Microsecond.NumberValue);
        Assert.Equal(7, cached.Nanosecond.NumberValue);
    }

    [Fact]
    public void DoesNotReadUnderlyingValueOnConstruction()
    {
        NumberWithEvaluationCounter<ushort> component =
            new NumberWithEvaluationCounter<ushort>(1);
        TimeWithEvaluationCounter underlyingValue = new TimeWithEvaluationCounter(
            component,
            component,
            component,
            component,
            component,
            component
        );

        _ = new CachedTime(underlyingValue);

        Assert.Equal(0, underlyingValue.AccessCounter);
        Assert.Equal(0, component.AccessCounter);
    }

    [Fact]
    public void EachComponentEvaluatesOnce()
    {
        NumberWithEvaluationCounter<ushort>[] components =
        [
            .. Enumerable
                .Range(0, 6)
                .Select(_ => new NumberWithEvaluationCounter<ushort>(1)),
        ];
        TimeWithEvaluationCounter underlyingValue = new TimeWithEvaluationCounter(
            components[0],
            components[1],
            components[2],
            components[3],
            components[4],
            components[5]
        );
        ITime cached = new CachedTime(underlyingValue);

        foreach (int i in Enumerable.Range(0, 100))
        {
            _ = cached.Hour.NumberValue;
            _ = cached.Minute.NumberValue;
            _ = cached.Second.NumberValue;
            _ = cached.Millisecond.NumberValue;
            _ = cached.Microsecond.NumberValue;
            _ = cached.Nanosecond.NumberValue;
        }

        Assert.Equal(components.Length, underlyingValue.AccessCounter);
        Assert.All(components, x => Assert.Equal(1, x.AccessCounter));
    }

    [Fact]
    public void FirstAccessReadsAllComponentsTogether()
    {
        INumber<ushort> source = new NumberChangingOnEveryRead();
        ITime cached = new CachedTime(
            new TimeWithEvaluationCounter(source, source, source, source, source, source)
        );

        List<INumber<ushort>> components = [];
        components.Add(cached.Hour);
        _ = source.NumberValue;
        components.Add(cached.Minute);
        _ = source.NumberValue;
        components.Add(cached.Second);
        _ = source.NumberValue;
        components.Add(cached.Millisecond);
        _ = source.NumberValue;
        components.Add(cached.Microsecond);
        _ = source.NumberValue;
        components.Add(cached.Nanosecond);

        Assert.Equal(
            Enumerable.Range(1, components.Count),
            components.Select(x => (int)x.NumberValue).Order()
        );
    }

    [Fact]
    public void ThrowsExceptionOnFirstAccessWhenTimeIsInvalid()
    {
        ITime cached = new CachedTime(new Time(new MaxUshort(), new UShort(0)));

        _ = Assert.Throws<ArgumentException>(() => cached.Hour);
        _ = Assert.Throws<ArgumentException>(() => cached.Minute);
        _ = Assert.Throws<ArgumentException>(() => cached.Second);
        _ = Assert.Throws<ArgumentException>(() => cached.Millisecond);
        _ = Assert.Throws<ArgumentException>(() => cached.Microsecond);
        _ = Assert.Throws<ArgumentException>(() => cached.Nanosecond);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedTime(new CurrentTime()).Equals(new CachedTime(new CurrentTime()))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedTime(new CurrentTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedTime(new CurrentTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedTime(new CurrentTime()).ToString()
        );
    }
}
