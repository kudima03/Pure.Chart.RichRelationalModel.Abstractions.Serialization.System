# Pure.Chart.RichRelationalModel.Abstractions.Serialization.System

`System.Text.Json` converters for the **Pure.Chart** rich relational model abstractions.

[![.NET build & test](https://github.com/kudima03/Pure.Chart.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Chart.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Chart.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Chart.RichRelationalModel.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Chart.RichRelationalModel.Abstractions.Serialization.System)](https://www.nuget.org/packages/Pure.Chart.RichRelationalModel.Abstractions.Serialization.System)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.Chart.RichRelationalModel.Abstractions.Serialization.System` provides `System.Text.Json` converters that enable serialization and deserialization of the `IChart*RichRelationalModel` interfaces defined in [`Pure.Chart.RichRelationalModel.Abstractions`](https://github.com/kudima03/Pure.Chart.RichRelationalModel.Abstractions). Each converter maps between JSON and the corresponding interface by using an internal record type that implements the interface.

## Converters

| Type | Converts |
|---|---|
| `ChartRichRelationalModelConverter` | `IChartRichRelationalModel` |
| `ChartTypeRichRelationalModelConverter` | `IChartTypeRichRelationalModel` |
| `AxisRichRelationalModelConverter` | `IAxisRichRelationalModel` |
| `ChartSeriesRichRelationalModelConverter` | `IChartSeriesRichRelationalModel` |
| `ChartRichRelationalModelAbstractionsConverters` | `IEnumerable<JsonConverter>` containing all four converters above |

`ChartRichRelationalModelAbstractionsConverters` is the entry point — enumerate it to register all converters at once.

`ChartRichRelationalModelConverter` also writes a chart whose `Type`, `XAxis` or `YAxis` is a plain `IChartType` or `IAxis` from `Pure.Chart.Model.Abstractions`: the part gets the chart's `TypeId`, `XAxisId` or `YAxisId` as its `Id`, so the JSON is the same as for a rich part with that `Id`, and it is read back as a rich part. Each series must be an `IChartSeriesRichRelationalModel`; a plain `IChartSeries` has no `Id`, and writing it throws `JsonException`.

A series is written as an object with `Id`, `ChartId`, `Legend`, `XAxisSource`, `YAxisSource`, `LineType` and `Color` (a hex color such as `#1f77b4`). `ChartRichRelationalModelConverter` writes each entry of `Series` in the same shape.

```json
{
  "Id": "4b7f0c1e-2d5a-4c8e-9f3b-6a1d2e3f4a5b",
  "ChartId": "9c8d7e6f-5a4b-4c3d-8e2f-1a0b9c8d7e6f",
  "Legend": "Revenue",
  "XAxisSource": "month",
  "YAxisSource": "revenue",
  "LineType": "dashed",
  "Color": "#1f77b4"
}
```

## Dependencies

- [`Pure.Chart.RichRelationalModel.Abstractions`](https://github.com/kudima03/Pure.Chart.RichRelationalModel.Abstractions/tree/0.1.0-preview.6.0.0) — composite `IChart*RichRelationalModel` interfaces that combine the base chart model interfaces with their relational model counterparts

This package does **not** reference a converter for `IGuid` and `IString`, the types of the chart ids, titles, legends and similar properties. Those converters come from [`Pure.Primitives.Abstractions.Serialization.System`](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System) (`PrimitiveConverters`), which you install and register yourself (see [Installation](#installation) and [Usage](#usage)).

## Target Frameworks

- .NET 7
- .NET 8
- .NET 9
- .NET 10
- .NET 11

## Installation

```
dotnet add package Pure.Chart.RichRelationalModel.Abstractions.Serialization.System
dotnet add package Pure.Primitives.Abstractions.Serialization.System --version 0.1.0-preview.0.3.0
```

`Pure.Primitives.Abstractions.Serialization.System` provides `PrimitiveConverters`, which write an `IGuid` as a GUID string and an `IString` as a JSON string. Without them, `IGuid` values are written as `{"GuidValue":"..."}` objects and `IString` values as arrays of `{"CharValue":"x"}` objects, and reading the JSON back throws `NotSupportedException`.

## Usage

```csharp
using System.Text.Json;
using Pure.Chart.RichRelationalModel.Abstractions;
using Pure.Chart.RichRelationalModel.Abstractions.Serialization.System;
using Pure.Primitives.Abstractions.Serialization.System;

JsonSerializerOptions options = new JsonSerializerOptions();

// IGuid and IString converters; register them in addition to the chart converters.
foreach (JsonConverter converter in new PrimitiveConverters())
{
    options.Converters.Add(converter);
}

foreach (JsonConverter converter in new ChartRichRelationalModelAbstractionsConverters())
{
    options.Converters.Add(converter);
}

// chart is any IChartRichRelationalModel
string json = JsonSerializer.Serialize(chart, options);
IChartRichRelationalModel deserialized =
    JsonSerializer.Deserialize<IChartRichRelationalModel>(json, options)!;
```
