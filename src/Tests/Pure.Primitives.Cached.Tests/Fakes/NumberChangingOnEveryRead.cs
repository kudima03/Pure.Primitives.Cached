using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Cached.Tests.Fakes;

public sealed record NumberChangingOnEveryRead : INumber<ushort>
{
    public ushort NumberValue => ++field;
}
