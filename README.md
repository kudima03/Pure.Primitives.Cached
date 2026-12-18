# Pure.Primitives.Cached

Memoized **Pure** primitive wrappers — evaluate the underlying value once and cache the result for all subsequent accesses.

[![.NET build & test](https://github.com/kudima03/Pure.Primitives.Cached/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Cached/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Primitives.Cached/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Cached/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Primitives.Cached)](https://www.nuget.org/packages/Pure.Primitives.Cached)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.Primitives.Cached` wraps any `Pure.Primitives.Abstractions` interface implementation and ensures its underlying value is computed exactly once. The cached value is stored on first access and reused on every subsequent call — useful when the wrapped primitive is an expensive composed operation tree.

## Types

| Type | Wraps | Cached property |
|------|-------|-----------------|
| `CachedBool` | `IBool` | `BoolValue` |
| `CachedChar` | `IChar` | `CharValue` |
| `CachedString` | `IString` | `TextValue` |
| `CachedNumber<T>` | `INumber<T>` | `NumberValue` |
| `CachedGuid` | `IGuid` | `GuidValue` |
| `CachedDate` | `IDate` | `Year`, `Month`, `Day` |
| `CachedTime` | `ITime` | `Hour`, `Minute`, `Second`, `Millisecond`, `Microsecond`, `Nanosecond` |
| `CachedDateTime` | `IDateTime` | `Year`, `Month`, `Day`, `Hour`, `Minute`, `Second`, `Millisecond`, `Microsecond`, `Nanosecond` |
| `CachedDayOfWeek` | `IDayOfWeek` | `DayNumberValue` |

All types are `sealed record`s and implement the corresponding `Pure.Primitives.Abstractions` interface. They implement `Equals`, `GetHashCode` and `ToString` as `throw new NotSupportedException()` — equality and formatting flow through the underlying value, not the wrapper.

Constructors never read the wrapped value. An error in it, such as an invalid `Date`, therefore surfaces on first access, not at construction.

`CachedDate`, `CachedTime` and `CachedDateTime` read all their components together on the first access of any of them, and keep them. The source is still read one component at a time, so a source that reads the clock separately for each component, such as `CurrentDateTime`, can change between two of these reads. Wrap the matching `*Snapshot` type, such as `CurrentDateTimeSnapshot`, when all components must describe exactly the same moment.

## Design Principles

- **Evaluate once** — the wrapped value is computed on first access; subsequent accesses return the cached value directly.
- **Transparent** — each `Cached*` type implements the same interface as its wrapped type, so it is a drop-in replacement.
- **AOT-compatible** — no reflection; fully compatible with Native AOT.

## Dependencies

- [`Pure.Primitives`](https://github.com/kudima03/Pure.Primitives) — concrete primitives that hold the cached date and time components
- [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions) — Pure primitive interfaces
