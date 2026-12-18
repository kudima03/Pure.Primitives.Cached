# Changelog

All notable changes to Pure.Primitives.Cached are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [2.0.0] — 2026-12-18

### Changed

- **Breaking:** `CachedDate`, `CachedTime` and `CachedDateTime` no longer read the wrapped value in their constructors. They read all components together on the first access of any of them. As a result:
  - An invalid `Date` or `Time` now throws on first access instead of at construction.
  - Wrapping `CurrentDate`, `CurrentTime` or `CurrentDateTime` now captures the moment of the first access, not of the construction.
- **Breaking:** `Equals` now throws `NotSupportedException` on every type, as `GetHashCode` and `ToString` already did. Previously, two instances holding equal values could silently compare as different. This also affects:
  - `==` and `!=` between two different instances of the same concrete type: compare the underlying values instead, e.g. `a.NumberValue == b.NumberValue`.
  - `x == null` on a non-null variable of a concrete type: use `x is null` instead.
  - APIs that call `Equals` internally, such as `List<T>.Contains`.
  - Your own records that hold these types and use the generated `Equals`: give them their own `Equals`.
- **Breaking:** Updated the `Pure.Primitives` dependency from 3.8.0 to 4.1.0.

## [1.3.0] — 2026-11-11

### Added

- Added `net11.0` target framework support.

### Changed

- Updated the `Pure.Primitives` dependency from 3.7.0 to 3.8.0.

## [1.2.0] — 2026-10-22

### Changed

- Updated the `Pure.Primitives` dependency from 3.6.5 to 3.7.0.
- `README.md` is now included in the NuGet package.

## [1.1.3] — 2026-06-25

- Maintenance release: dependency and build updates.

## [1.1.2] — 2026-05-28

- Maintenance release: dependency and build updates.

## [1.1.1] — 2026-05-07

- Maintenance release: dependency and build updates.

## [1.1.0] — 2025-12-10

### Added

- Multi-targeting: the package now also targets `net7.0`, `net8.0`, and
  `net10.0`, in addition to `net9.0`.

## [1.0.0] — 2025-11-02

### Fixed

- `CachedBool.BoolValue`, `CachedChar.CharValue`,
  `CachedDayOfWeek.DayNumberValue`, `CachedGuid.GuidValue`,
  `CachedNumber<T>.NumberValue`, and `CachedString.TextValue` are now
  public properties instead of explicit interface implementations, so
  the cached value can be read directly from the concrete type without
  casting to the wrapped `Pure.Primitives.Abstractions` interface.

### Added

- Package marked AOT- and trimming-compatible (`IsAotCompatible`).

## [0.1.0] — 2025-06-11

### Added

- Initial release with memoized wrappers for every `Pure.Primitives.Abstractions`
  primitive: `CachedBool`, `CachedChar`, `CachedString`, `CachedNumber<T>`,
  `CachedGuid`, `CachedDayOfWeek`, `CachedTime`, `CachedDate`, and
  `CachedDateTime`. Each is a `sealed record` that computes the wrapped
  value once on first access and caches it for all subsequent reads.
