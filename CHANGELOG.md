# Changelog

All notable changes to Pure.Chart.RichRelationalModel.Abstractions.Serialization.System
are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.4.0.1] — 2026-12-21

### Fixed

- **`ChartRichRelationalModelConverter`** no longer throws
  `InvalidCastException` when the chart's `Type`, `XAxis` or `YAxis` is a
  plain `IChartType` or `IAxis` rather than a rich relational model. Such a
  part is written with the chart's `TypeId`, `XAxisId` or `YAxisId` as its
  `Id`, in exactly the JSON a rich part with that `Id` would produce, and is
  read back as a rich part. JSON for charts made of rich parts is unchanged.
- A series that is a plain `IChartSeries` has no `Id`, so writing it now
  throws a `JsonException` that names the missing `Id` instead of an
  `InvalidCastException`.

## [0.1.0-preview.4.0.0] — 2026-12-17

### Changed

- **`ChartSeriesRichRelationalModelConverter`** now reads and writes a
  `Color` property (a hex color string such as `#1f77b4`) after `LineType`,
  matching the `IChartSeriesRichRelationalModel` contract in
  `Pure.Chart.RichRelationalModel.Abstractions` 0.1.0-preview.6.0.0. Series
  nested in **`ChartRichRelationalModelConverter`** include it as well. JSON
  produced by earlier versions, which has no `Color`, is no longer compatible.
- Requires `Pure.Chart.RichRelationalModel.Abstractions` 0.1.0-preview.6.0.0.
- README usage now registers the primitive converters, and the license badge
  links to the existing `LICENSE` file.

## [0.1.0-preview.3.1.0] — 2026-11-11

### Added

- **.NET 11** support: the package now also targets `net11.0`.

### Changed

- Requires `Pure.Chart.RichRelationalModel.Abstractions` 0.1.0-preview.5.1.0.

## [0.1.0-preview.3.0.0] — 2026-10-23

### Changed

- **`ChartSeriesRichRelationalModelConverter`** now reads and writes a
  `LineType` property after `YAxisSource`, matching the
  `IChartSeriesRichRelationalModel` contract in
  `Pure.Chart.RichRelationalModel.Abstractions` 0.1.0-preview.5.0.0. Series
  nested in **`ChartRichRelationalModelConverter`** include it as well. JSON
  produced by earlier versions, which has no `LineType`, is no longer
  compatible.
- Requires `Pure.Chart.RichRelationalModel.Abstractions` 0.1.0-preview.5.0.0.

## [0.1.0-preview.2.0.1] — 2026-06-07

### Changed

- Maintenance release: dependency and build updates.

## [0.1.0-preview.2.0.0] — 2026-04-26

### Changed

- **`AxisRichRelationalModelConverter`** no longer reads or writes a
  `ChartId` property, matching the `IAxisRichRelationalModel` contract in
  `Pure.Chart.RichRelationalModel.Abstractions`. JSON previously produced
  by this converter that includes `chartId` is no longer compatible.

## [0.1.0-preview.1.0.0] — 2026-04-20

### Changed

- **`SeriesRichRelationalModelConverter`** renamed to
  **`ChartSeriesRichRelationalModelConverter`**, and now converts
  `IChartSeriesRichRelationalModel` instead of `ISeriesRichRelationalModel`,
  following the corresponding rename upstream in
  `Pure.Chart.RichRelationalModel.Abstractions`.
- **`ChartRichRelationalModelConverter`** updated accordingly: the `Series`
  property on the deserialized model is now
  `IEnumerable<IChartSeriesRichRelationalModel>`.
- **`ChartRichRelationalModelAbstractionsConverters`** now yields a
  `ChartSeriesRichRelationalModelConverter` in place of the removed
  `SeriesRichRelationalModelConverter`.

## [0.1.0-preview.0.1.0] — 2026-04-06

### Added

Initial release. `System.Text.Json` converters for the
`Pure.Chart.RichRelationalModel.Abstractions` model types:

- **`AxisRichRelationalModelConverter`** — converts `IAxisRichRelationalModel`
  (`Id`, `ChartId`, `Legend`).
- **`ChartTypeRichRelationalModelConverter`** — converts
  `IChartTypeRichRelationalModel` (`Id`, `Name`).
- **`SeriesRichRelationalModelConverter`** — converts
  `ISeriesRichRelationalModel` (`Id`, `ChartId`, `Legend`, `XAxisSource`,
  `YAxisSource`).
- **`ChartRichRelationalModelConverter`** — converts
  `IChartRichRelationalModel` (`Id`, `Title`, `Description`, `TypeId`,
  `Type`, `XAxisId`, `XAxis`, `YAxisId`, `YAxis`, `Series`), composing the
  converters above.
- **`ChartRichRelationalModelAbstractionsConverters`** — an
  `IEnumerable<JsonConverter>` bundling all of the above converters for
  registration with `JsonSerializerOptions`.
