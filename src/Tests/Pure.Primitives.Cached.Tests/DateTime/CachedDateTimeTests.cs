using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Cached.DateTime;
using Pure.Primitives.Cached.Tests.Fakes;
using Pure.Primitives.DateTime;
using Pure.Primitives.Number;

namespace Pure.Primitives.Cached.Tests.DateTime;

using Date = Primitives.Date.Date;
using DateTime = Primitives.DateTime.DateTime;
using Time = Primitives.Time.Time;

public sealed record CachedDateTimeTests
{
    [Fact]
    public void UnderlyingValueIsCached()
    {
        NumberWithEvaluationCounter<ushort> underlyingYear =
            new NumberWithEvaluationCounter<ushort>(2000);
        NumberWithEvaluationCounter<ushort> underlyingMonth =
            new NumberWithEvaluationCounter<ushort>(1);
        NumberWithEvaluationCounter<ushort> underlyingDay =
            new NumberWithEvaluationCounter<ushort>(17);
        NumberWithEvaluationCounter<ushort> underlyingHour =
            new NumberWithEvaluationCounter<ushort>(12);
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

        IDateTime cached = new CachedDateTime(
            new DateTime(
                new Date(underlyingDay, underlyingMonth, underlyingYear),
                new Time(
                    underlyingHour,
                    underlyingMinute,
                    underlyingSecond,
                    underlyingMillisecond,
                    underlyingMicrosecond,
                    underlyingNanosecond
                )
            )
        );

        foreach (int i in Enumerable.Range(0, 100))
        {
            _ = cached.Year.NumberValue;
            _ = cached.Month.NumberValue;
            _ = cached.Day.NumberValue;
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
                underlyingYear,
                underlyingMonth,
                underlyingDay,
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
        IDateTime cached = new CachedDateTime(
            new DateTimeWithEvaluationCounter(
                new UShort(17),
                new UShort(2),
                new UShort(2000),
                new UShort(12),
                new UShort(3),
                new UShort(4),
                new UShort(5),
                new UShort(6),
                new UShort(7)
            )
        );

        Assert.Equal(17, cached.Day.NumberValue);
        Assert.Equal(2, cached.Month.NumberValue);
        Assert.Equal(2000, cached.Year.NumberValue);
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
        DateTimeWithEvaluationCounter underlyingValue = new DateTimeWithEvaluationCounter(
            component,
            component,
            component,
            component,
            component,
            component,
            component,
            component,
            component
        );

        _ = new CachedDateTime(underlyingValue);

        Assert.Equal(0, underlyingValue.AccessCounter);
        Assert.Equal(0, component.AccessCounter);
    }

    [Fact]
    public void EachComponentEvaluatesOnce()
    {
        NumberWithEvaluationCounter<ushort>[] components =
        [
            .. Enumerable
                .Range(0, 9)
                .Select(_ => new NumberWithEvaluationCounter<ushort>(1)),
        ];
        DateTimeWithEvaluationCounter underlyingValue = new DateTimeWithEvaluationCounter(
            components[0],
            components[1],
            components[2],
            components[3],
            components[4],
            components[5],
            components[6],
            components[7],
            components[8]
        );
        IDateTime cached = new CachedDateTime(underlyingValue);

        foreach (int i in Enumerable.Range(0, 100))
        {
            _ = cached.Day.NumberValue;
            _ = cached.Month.NumberValue;
            _ = cached.Year.NumberValue;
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
        IDateTime cached = new CachedDateTime(
            new DateTimeWithEvaluationCounter(
                source,
                source,
                source,
                source,
                source,
                source,
                source,
                source,
                source
            )
        );

        List<INumber<ushort>> components = [];
        components.Add(cached.Day);
        _ = source.NumberValue;
        components.Add(cached.Month);
        _ = source.NumberValue;
        components.Add(cached.Year);
        _ = source.NumberValue;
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
    public void ThrowsExceptionOnFirstAccessWhenDateIsInvalid()
    {
        IDateTime cached = new CachedDateTime(
            new DateTime(
                new Date(new MaxUshort(), new UShort(1), new UShort(2000)),
                new Time(new UShort(0), new UShort(0))
            )
        );

        _ = Assert.Throws<ArgumentException>(() => cached.Day);
        _ = Assert.Throws<ArgumentException>(() => cached.Month);
        _ = Assert.Throws<ArgumentException>(() => cached.Year);
        _ = Assert.Throws<ArgumentException>(() => cached.Hour);
        _ = Assert.Throws<ArgumentException>(() => cached.Minute);
        _ = Assert.Throws<ArgumentException>(() => cached.Second);
        _ = Assert.Throws<ArgumentException>(() => cached.Millisecond);
        _ = Assert.Throws<ArgumentException>(() => cached.Microsecond);
        _ = Assert.Throws<ArgumentException>(() => cached.Nanosecond);
    }

    [Fact]
    public void ThrowsExceptionOnFirstAccessWhenTimeIsInvalid()
    {
        IDateTime cached = new CachedDateTime(
            new DateTime(
                new Date(new UShort(1), new UShort(1), new UShort(2000)),
                new Time(new MaxUshort(), new UShort(0))
            )
        );

        _ = Assert.Throws<ArgumentException>(() => cached.Day);
        _ = Assert.Throws<ArgumentException>(() => cached.Month);
        _ = Assert.Throws<ArgumentException>(() => cached.Year);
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
            new CachedDateTime(new CurrentDateTime()).Equals(
                new CachedDateTime(new CurrentDateTime())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedDateTime(new CurrentDateTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedDateTime(new CurrentDateTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedDateTime(new CurrentDateTime()).ToString()
        );
    }
}
