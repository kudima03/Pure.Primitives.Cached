using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Cached.Date;
using Pure.Primitives.Cached.Tests.Fakes;
using Pure.Primitives.Date;
using Pure.Primitives.Number;

namespace Pure.Primitives.Cached.Tests.Date;

using Date = Primitives.Date.Date;

public sealed record CachedDateTests
{
    [Fact]
    public void UnderlyingValueIsCached()
    {
        NumberWithEvaluationCounter<ushort> underlyingYear =
            new NumberWithEvaluationCounter<ushort>(2000);
        NumberWithEvaluationCounter<ushort> underlyingMonth =
            new NumberWithEvaluationCounter<ushort>(1);
        NumberWithEvaluationCounter<ushort> underlyingDay =
            new NumberWithEvaluationCounter<ushort>(1);

        IDate cached = new CachedDate(
            new Date(underlyingDay, underlyingMonth, underlyingYear)
        );

        foreach (int i in Enumerable.Range(0, 100))
        {
            _ = cached.Year.NumberValue;
            _ = cached.Month.NumberValue;
            _ = cached.Day.NumberValue;
        }

        Assert.True(
            new[] { underlyingYear, underlyingMonth, underlyingDay }.All(x =>
                x.AccessCounter == 2
            )
        );
    }

    [Fact]
    public void ReturnsUnderlyingValues()
    {
        IDate cached = new CachedDate(
            new DateWithEvaluationCounter(new UShort(17), new UShort(2), new UShort(2000))
        );

        Assert.Equal(17, cached.Day.NumberValue);
        Assert.Equal(2, cached.Month.NumberValue);
        Assert.Equal(2000, cached.Year.NumberValue);
    }

    [Fact]
    public void DoesNotReadUnderlyingValueOnConstruction()
    {
        NumberWithEvaluationCounter<ushort> component =
            new NumberWithEvaluationCounter<ushort>(1);
        DateWithEvaluationCounter underlyingValue = new DateWithEvaluationCounter(
            component,
            component,
            component
        );

        _ = new CachedDate(underlyingValue);

        Assert.Equal(0, underlyingValue.AccessCounter);
        Assert.Equal(0, component.AccessCounter);
    }

    [Fact]
    public void EachComponentEvaluatesOnce()
    {
        NumberWithEvaluationCounter<ushort>[] components =
        [
            .. Enumerable
                .Range(0, 3)
                .Select(_ => new NumberWithEvaluationCounter<ushort>(1)),
        ];
        DateWithEvaluationCounter underlyingValue = new DateWithEvaluationCounter(
            components[0],
            components[1],
            components[2]
        );
        IDate cached = new CachedDate(underlyingValue);

        foreach (int i in Enumerable.Range(0, 100))
        {
            _ = cached.Day.NumberValue;
            _ = cached.Month.NumberValue;
            _ = cached.Year.NumberValue;
        }

        Assert.Equal(components.Length, underlyingValue.AccessCounter);
        Assert.All(components, x => Assert.Equal(1, x.AccessCounter));
    }

    [Fact]
    public void FirstAccessReadsAllComponentsTogether()
    {
        INumber<ushort> source = new NumberChangingOnEveryRead();
        IDate cached = new CachedDate(
            new DateWithEvaluationCounter(source, source, source)
        );

        List<INumber<ushort>> components = [];
        components.Add(cached.Day);
        _ = source.NumberValue;
        components.Add(cached.Month);
        _ = source.NumberValue;
        components.Add(cached.Year);

        Assert.Equal(
            Enumerable.Range(1, components.Count),
            components.Select(x => (int)x.NumberValue).Order()
        );
    }

    [Fact]
    public void ThrowsExceptionOnFirstAccessWhenDateIsInvalid()
    {
        IDate cached = new CachedDate(
            new Date(new MaxUshort(), new UShort(1), new UShort(2000))
        );

        _ = Assert.Throws<ArgumentException>(() => cached.Day);
        _ = Assert.Throws<ArgumentException>(() => cached.Month);
        _ = Assert.Throws<ArgumentException>(() => cached.Year);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedDate(new CurrentDate()).Equals(new CachedDate(new CurrentDate()))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedDate(new CurrentDate()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedDate(new CurrentDate()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CachedDate(new CurrentDate()).ToString()
        );
    }
}
