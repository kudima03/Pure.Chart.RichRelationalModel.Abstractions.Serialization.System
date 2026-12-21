using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Chart.RichRelationalModel.Abstractions.Serialization.System.Tests.Doubles;
using Pure.Chart.RichRelationalModel.HashCodes;
using Pure.Primitives.Abstractions.Serialization.System;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Char = Pure.Primitives.Char.Char;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;
using SystemGuid = System.Guid;

namespace Pure.Chart.RichRelationalModel.Abstractions.Serialization.System.Tests;

public sealed record ChartRichRelationalModelConverterTests
{
    private readonly JsonSerializerOptions _options;

    public ChartRichRelationalModelConverterTests()
    {
        _options = new JsonSerializerOptions();

        foreach (JsonConverter converter in new PrimitiveConverters())
        {
            _options.Converters.Add(converter);
        }

        foreach (
            JsonConverter converter in new ChartRichRelationalModelAbstractionsConverters()
        )
        {
            _options.Converters.Add(converter);
        }

        _options.WriteIndented = true;
        _options.NewLine = "\n";
    }

    [Fact]
    public void Write()
    {
        Guid chartId = new Guid();
        IString title = new RandomString(new Char('a'), new Char('z'));
        IString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        IString typeName = new RandomString(new Char('a'), new Char('z'));
        ChartTypeRichRelationalModel type = new ChartTypeRichRelationalModel(
            typeId,
            typeName
        );

        Guid xAxisId = new Guid();

        IString xAxisLegend = new RandomString(new Char('a'), new Char('z'));
        AxisRichRelationalModel xAxis = new AxisRichRelationalModel(xAxisId, xAxisLegend);

        Guid yAxisId = new Guid();

        _ = new Guid();
        IString yAxisLegend = new RandomString(new Char('a'), new Char('z'));
        AxisRichRelationalModel yAxis = new AxisRichRelationalModel(yAxisId, yAxisLegend);

        Guid seriesId = new Guid();
        Guid seriesChartId = new Guid();
        IString seriesLegend = new RandomString(new Char('a'), new Char('z'));
        IString xAxisSource = new RandomString(new Char('a'), new Char('z'));
        IString yAxisSource = new RandomString(new Char('a'), new Char('z'));
        IString lineType = new RandomString(new Char('a'), new Char('z'));
        IString color = new RandomString(new Char('a'), new Char('z'));
        ChartSeriesRichRelationalModelDouble series =
            new ChartSeriesRichRelationalModelDouble(
                seriesId,
                seriesChartId,
                seriesLegend,
                xAxisSource,
                yAxisSource,
                lineType,
                color
            );

        IChartRichRelationalModel chart = new ChartRichRelationalModel(
            chartId,
            title,
            description,
            typeId,
            type,
            xAxisId,
            xAxis,
            yAxisId,
            yAxis,
            [series]
        );

        string serialized = JsonSerializer.Serialize(chart, _options);

        Assert.Equal(
            $$"""
            {
              "Id": "{{chartId.GuidValue}}",
              "Title": "{{title.TextValue}}",
              "Description": "{{description.TextValue}}",
              "TypeId": "{{typeId.GuidValue}}",
              "Type": {
                "Id": "{{typeId.GuidValue}}",
                "Name": "{{typeName.TextValue}}"
              },
              "XAxisId": "{{xAxisId.GuidValue}}",
              "XAxis": {
                "Id": "{{xAxisId.GuidValue}}",
                "Legend": "{{xAxisLegend.TextValue}}"
              },
              "YAxisId": "{{yAxisId.GuidValue}}",
              "YAxis": {
                "Id": "{{yAxisId.GuidValue}}",
                "Legend": "{{yAxisLegend.TextValue}}"
              },
              "Series": [
                {
                  "Id": "{{seriesId.GuidValue}}",
                  "ChartId": "{{seriesChartId.GuidValue}}",
                  "Legend": "{{seriesLegend.TextValue}}",
                  "XAxisSource": "{{xAxisSource.TextValue}}",
                  "YAxisSource": "{{yAxisSource.TextValue}}",
                  "LineType": "{{lineType.TextValue}}",
                  "Color": "{{color.TextValue}}"
                }
              ]
            }
            """,
            serialized
        );
    }

    [Fact]
    public void WriteRichPartsAsBefore()
    {
        IChartRichRelationalModel chart = new ChartRichRelationalModel(
            new Guid(new SystemGuid("0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b")),
            new String("Revenue"),
            new String("Monthly revenue"),
            new Guid(new SystemGuid("1c2d3e4f-5a6b-4c7d-9e8f-0a1b2c3d4e5f")),
            new ChartTypeRichRelationalModel(
                new Guid(new SystemGuid("2d3e4f5a-6b7c-4d8e-8f9a-1b2c3d4e5f6a")),
                new String("line")
            ),
            new Guid(new SystemGuid("3e4f5a6b-7c8d-4e9f-9a0b-2c3d4e5f6a7b")),
            new AxisRichRelationalModel(
                new Guid(new SystemGuid("4f5a6b7c-8d9e-4f0a-8b1c-3d4e5f6a7b8c")),
                new String("month")
            ),
            new Guid(new SystemGuid("5a6b7c8d-9e0f-4a1b-9c2d-4e5f6a7b8c9d")),
            new AxisRichRelationalModel(
                new Guid(new SystemGuid("6b7c8d9e-0f1a-4b2c-8d3e-5f6a7b8c9d0e")),
                new String("revenue")
            ),
            [
                new ChartSeriesRichRelationalModelDouble(
                    new Guid(new SystemGuid("7c8d9e0f-1a2b-4c3d-9e4f-6a7b8c9d0e1f")),
                    new Guid(new SystemGuid("0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b")),
                    new String("Revenue"),
                    new String("month"),
                    new String("revenue"),
                    new String("dashed"),
                    new String("#1f77b4")
                ),
            ]
        );

        Assert.Equal(
            /*lang=json,strict*/
            """
            {
              "Id": "0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b",
              "Title": "Revenue",
              "Description": "Monthly revenue",
              "TypeId": "1c2d3e4f-5a6b-4c7d-9e8f-0a1b2c3d4e5f",
              "Type": {
                "Id": "2d3e4f5a-6b7c-4d8e-8f9a-1b2c3d4e5f6a",
                "Name": "line"
              },
              "XAxisId": "3e4f5a6b-7c8d-4e9f-9a0b-2c3d4e5f6a7b",
              "XAxis": {
                "Id": "4f5a6b7c-8d9e-4f0a-8b1c-3d4e5f6a7b8c",
                "Legend": "month"
              },
              "YAxisId": "5a6b7c8d-9e0f-4a1b-9c2d-4e5f6a7b8c9d",
              "YAxis": {
                "Id": "6b7c8d9e-0f1a-4b2c-8d3e-5f6a7b8c9d0e",
                "Legend": "revenue"
              },
              "Series": [
                {
                  "Id": "7c8d9e0f-1a2b-4c3d-9e4f-6a7b8c9d0e1f",
                  "ChartId": "0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b",
                  "Legend": "Revenue",
                  "XAxisSource": "month",
                  "YAxisSource": "revenue",
                  "LineType": "dashed",
                  "Color": "#1f77b4"
                }
              ]
            }
            """,
            JsonSerializer.Serialize(chart, _options)
        );
    }

    [Fact]
    public void ReadJsonWrittenBefore()
    {
        IChartTypeRichRelationalModel type = new ChartTypeRichRelationalModel(
            new Guid(new SystemGuid("2d3e4f5a-6b7c-4d8e-8f9a-1b2c3d4e5f6a")),
            new String("line")
        );
        IAxisRichRelationalModel xAxis = new AxisRichRelationalModel(
            new Guid(new SystemGuid("4f5a6b7c-8d9e-4f0a-8b1c-3d4e5f6a7b8c")),
            new String("month")
        );
        IAxisRichRelationalModel yAxis = new AxisRichRelationalModel(
            new Guid(new SystemGuid("6b7c8d9e-0f1a-4b2c-8d3e-5f6a7b8c9d0e")),
            new String("revenue")
        );
        IChartSeriesRichRelationalModel series = new ChartSeriesRichRelationalModelDouble(
            new Guid(new SystemGuid("7c8d9e0f-1a2b-4c3d-9e4f-6a7b8c9d0e1f")),
            new Guid(new SystemGuid("0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b")),
            new String("Revenue"),
            new String("month"),
            new String("revenue"),
            new String("dashed"),
            new String("#1f77b4")
        );
        IChartRichRelationalModel expected = new ChartRichRelationalModel(
            new Guid(new SystemGuid("0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b")),
            new String("Revenue"),
            new String("Monthly revenue"),
            new Guid(new SystemGuid("1c2d3e4f-5a6b-4c7d-9e8f-0a1b2c3d4e5f")),
            type,
            new Guid(new SystemGuid("3e4f5a6b-7c8d-4e9f-9a0b-2c3d4e5f6a7b")),
            xAxis,
            new Guid(new SystemGuid("5a6b7c8d-9e0f-4a1b-9c2d-4e5f6a7b8c9d")),
            yAxis,
            [series]
        );

        IChartRichRelationalModel deserialized =
            JsonSerializer.Deserialize<IChartRichRelationalModel>(
                /*lang=json,strict*/
                """
                {
                  "Id": "0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b",
                  "Title": "Revenue",
                  "Description": "Monthly revenue",
                  "TypeId": "1c2d3e4f-5a6b-4c7d-9e8f-0a1b2c3d4e5f",
                  "Type": {
                    "Id": "2d3e4f5a-6b7c-4d8e-8f9a-1b2c3d4e5f6a",
                    "Name": "line"
                  },
                  "XAxisId": "3e4f5a6b-7c8d-4e9f-9a0b-2c3d4e5f6a7b",
                  "XAxis": {
                    "Id": "4f5a6b7c-8d9e-4f0a-8b1c-3d4e5f6a7b8c",
                    "Legend": "month"
                  },
                  "YAxisId": "5a6b7c8d-9e0f-4a1b-9c2d-4e5f6a7b8c9d",
                  "YAxis": {
                    "Id": "6b7c8d9e-0f1a-4b2c-8d3e-5f6a7b8c9d0e",
                    "Legend": "revenue"
                  },
                  "Series": [
                    {
                      "Id": "7c8d9e0f-1a2b-4c3d-9e4f-6a7b8c9d0e1f",
                      "ChartId": "0b9a4f3e-1c2d-4e5f-8a6b-7c8d9e0f1a2b",
                      "Legend": "Revenue",
                      "XAxisSource": "month",
                      "YAxisSource": "revenue",
                      "LineType": "dashed",
                      "Color": "#1f77b4"
                    }
                  ]
                }
                """,
                _options
            )!;

        Assert.True(
            new ChartRichRelationalModelHash(expected).SequenceEqual(
                new ChartRichRelationalModelHash(deserialized)
            )
        );
        Assert.True(
            new ChartTypeRichRelationalModelHash(type).SequenceEqual(
                new ChartTypeRichRelationalModelHash(
                    (IChartTypeRichRelationalModel)deserialized.Type
                )
            )
        );
        Assert.True(
            new AxisRichRelationalModelHash(xAxis).SequenceEqual(
                new AxisRichRelationalModelHash(
                    (IAxisRichRelationalModel)deserialized.XAxis
                )
            )
        );
        Assert.True(
            new AxisRichRelationalModelHash(yAxis).SequenceEqual(
                new AxisRichRelationalModelHash(
                    (IAxisRichRelationalModel)deserialized.YAxis
                )
            )
        );
        Assert.True(
            new ChartSeriesRichRelationalModelHash(series).SequenceEqual(
                new ChartSeriesRichRelationalModelHash(
                    (IChartSeriesRichRelationalModel)deserialized.Series.Single()
                )
            )
        );
    }

    [Fact]
    public void Read()
    {
        Guid chartId = new Guid();
        IString title = new RandomString(new Char('a'), new Char('z'));
        IString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        IString typeName = new RandomString(new Char('a'), new Char('z'));

        Guid xAxisId = new Guid();

        IString xAxisLegend = new RandomString(new Char('a'), new Char('z'));

        Guid yAxisId = new Guid();
        IString yAxisLegend = new RandomString(new Char('a'), new Char('z'));

        Guid seriesId = new Guid();
        Guid seriesChartId = new Guid();
        IString seriesLegend = new RandomString(new Char('a'), new Char('z'));
        IString xAxisSource = new RandomString(new Char('a'), new Char('z'));
        IString yAxisSource = new RandomString(new Char('a'), new Char('z'));
        IString lineType = new RandomString(new Char('a'), new Char('z'));
        IString color = new RandomString(new Char('a'), new Char('z'));

        IChartRichRelationalModel expected = new ChartRichRelationalModel(
            chartId,
            title,
            description,
            typeId,
            new ChartTypeRichRelationalModel(typeId, typeName),
            xAxisId,
            new AxisRichRelationalModel(xAxisId, xAxisLegend),
            yAxisId,
            new AxisRichRelationalModel(yAxisId, yAxisLegend),
            [
                new ChartSeriesRichRelationalModelDouble(
                    seriesId,
                    seriesChartId,
                    seriesLegend,
                    xAxisSource,
                    yAxisSource,
                    lineType,
                    color
                ),
            ]
        );

        string input = $$"""
            {
              "Id": "{{chartId.GuidValue}}",
              "Title": "{{title.TextValue}}",
              "Description": "{{description.TextValue}}",
              "TypeId": "{{typeId.GuidValue}}",
              "Type": {
                "Id": "{{typeId.GuidValue}}",
                "Name": "{{typeName.TextValue}}"
              },
              "XAxisId": "{{xAxisId.GuidValue}}",
              "XAxis": {
                "Id": "{{xAxisId.GuidValue}}",

                "Legend": "{{xAxisLegend.TextValue}}"
              },
              "YAxisId": "{{yAxisId.GuidValue}}",
              "YAxis": {
                "Id": "{{yAxisId.GuidValue}}",
                "Legend": "{{yAxisLegend.TextValue}}"
              },
              "Series": [
                {
                  "Id": "{{seriesId.GuidValue}}",
                  "ChartId": "{{seriesChartId.GuidValue}}",
                  "Legend": "{{seriesLegend.TextValue}}",
                  "XAxisSource": "{{xAxisSource.TextValue}}",
                  "YAxisSource": "{{yAxisSource.TextValue}}",
                  "LineType": "{{lineType.TextValue}}",
                  "Color": "{{color.TextValue}}"
                }
              ]
            }
            """;

        Assert.True(
            new ChartRichRelationalModelHash(expected).SequenceEqual(
                new ChartRichRelationalModelHash(
                    JsonSerializer.Deserialize<IChartRichRelationalModel>(
                        input,
                        _options
                    )!
                )
            )
        );
    }

    [Fact]
    public void RoundTrip()
    {
        Guid chartId = new Guid();
        IString title = new RandomString(new Char('a'), new Char('z'));
        IString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        IString typeName = new RandomString(new Char('a'), new Char('z'));

        Guid xAxisId = new Guid();

        IString xAxisLegend = new RandomString(new Char('a'), new Char('z'));

        Guid yAxisId = new Guid();
        IString yAxisLegend = new RandomString(new Char('a'), new Char('z'));

        Guid seriesId = new Guid();
        Guid seriesChartId = new Guid();
        IString seriesLegend = new RandomString(new Char('a'), new Char('z'));
        IString xAxisSource = new RandomString(new Char('a'), new Char('z'));
        IString yAxisSource = new RandomString(new Char('a'), new Char('z'));
        IString lineType = new RandomString(new Char('a'), new Char('z'));
        IString color = new RandomString(new Char('a'), new Char('z'));

        IChartRichRelationalModel chart = new ChartRichRelationalModel(
            chartId,
            title,
            description,
            typeId,
            new ChartTypeRichRelationalModel(typeId, typeName),
            xAxisId,
            new AxisRichRelationalModel(xAxisId, xAxisLegend),
            yAxisId,
            new AxisRichRelationalModel(yAxisId, yAxisLegend),
            [
                new ChartSeriesRichRelationalModelDouble(
                    seriesId,
                    seriesChartId,
                    seriesLegend,
                    xAxisSource,
                    yAxisSource,
                    lineType,
                    color
                ),
            ]
        );

        IChartRichRelationalModel deserialized =
            JsonSerializer.Deserialize<IChartRichRelationalModel>(
                JsonSerializer.Serialize(chart, _options),
                _options
            )!;

        Assert.True(
            new ChartRichRelationalModelHash(chart).SequenceEqual(
                new ChartRichRelationalModelHash(deserialized)
            )
        );
    }

    [Fact]
    public void WriteNoSeries()
    {
        Guid chartId = new Guid();
        IString title = new RandomString(new Char('a'), new Char('z'));
        IString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        IString typeName = new RandomString(new Char('a'), new Char('z'));

        Guid xAxisId = new Guid();

        IString xAxisLegend = new RandomString(new Char('a'), new Char('z'));

        Guid yAxisId = new Guid();
        IString yAxisLegend = new RandomString(new Char('a'), new Char('z'));

        IChartRichRelationalModel chart = new ChartRichRelationalModel(
            chartId,
            title,
            description,
            typeId,
            new ChartTypeRichRelationalModel(typeId, typeName),
            xAxisId,
            new AxisRichRelationalModel(xAxisId, xAxisLegend),
            yAxisId,
            new AxisRichRelationalModel(yAxisId, yAxisLegend),
            []
        );

        string serialized = JsonSerializer.Serialize(chart, _options);

        Assert.Equal(
            $$"""
            {
              "Id": "{{chartId.GuidValue}}",
              "Title": "{{title.TextValue}}",
              "Description": "{{description.TextValue}}",
              "TypeId": "{{typeId.GuidValue}}",
              "Type": {
                "Id": "{{typeId.GuidValue}}",
                "Name": "{{typeName.TextValue}}"
              },
              "XAxisId": "{{xAxisId.GuidValue}}",
              "XAxis": {
                "Id": "{{xAxisId.GuidValue}}",
                "Legend": "{{xAxisLegend.TextValue}}"
              },
              "YAxisId": "{{yAxisId.GuidValue}}",
              "YAxis": {
                "Id": "{{yAxisId.GuidValue}}",
                "Legend": "{{yAxisLegend.TextValue}}"
              },
              "Series": []
            }
            """,
            serialized
        );
    }

    [Fact]
    public void RoundTripMultipleSeries()
    {
        Guid chartId = new Guid();
        IString title = new RandomString(new Char('a'), new Char('z'));
        IString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        IString typeName = new RandomString(new Char('a'), new Char('z'));

        Guid xAxisId = new Guid();

        IString xAxisLegend = new RandomString(new Char('a'), new Char('z'));

        Guid yAxisId = new Guid();
        IString yAxisLegend = new RandomString(new Char('a'), new Char('z'));

        IChartRichRelationalModel chart = new ChartRichRelationalModel(
            chartId,
            title,
            description,
            typeId,
            new ChartTypeRichRelationalModel(typeId, typeName),
            xAxisId,
            new AxisRichRelationalModel(xAxisId, xAxisLegend),
            yAxisId,
            new AxisRichRelationalModel(yAxisId, yAxisLegend),
            [
                new ChartSeriesRichRelationalModelDouble(
                    new Guid(),
                    new Guid(),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
                new ChartSeriesRichRelationalModelDouble(
                    new Guid(),
                    new Guid(),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
                new ChartSeriesRichRelationalModelDouble(
                    new Guid(),
                    new Guid(),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
            ]
        );

        IChartRichRelationalModel deserialized =
            JsonSerializer.Deserialize<IChartRichRelationalModel>(
                JsonSerializer.Serialize(chart, _options),
                _options
            )!;

        Assert.True(
            new ChartRichRelationalModelHash(chart).SequenceEqual(
                new ChartRichRelationalModelHash(deserialized)
            )
        );
    }

    [Fact]
    public void WritePlainTypeAndAxesAsRich()
    {
        Guid chartId = new Guid();
        IString title = new RandomString(new Char('a'), new Char('z'));
        IString description = new RandomString(new Char('a'), new Char('z'));
        Guid typeId = new Guid();
        IString typeName = new RandomString(new Char('a'), new Char('z'));
        Guid xAxisId = new Guid();
        IString xAxisLegend = new RandomString(new Char('a'), new Char('z'));
        Guid yAxisId = new Guid();
        IString yAxisLegend = new RandomString(new Char('a'), new Char('z'));
        ChartSeriesRichRelationalModelDouble series =
            new ChartSeriesRichRelationalModelDouble(
                new Guid(),
                chartId,
                new RandomString(new Char('a'), new Char('z')),
                new RandomString(new Char('a'), new Char('z')),
                new RandomString(new Char('a'), new Char('z')),
                new RandomString(new Char('a'), new Char('z')),
                new RandomString(new Char('a'), new Char('z'))
            );

        IChartRichRelationalModel plain = new ChartRichRelationalModel(
            chartId,
            title,
            description,
            typeId,
            new ChartTypeDouble(typeName),
            xAxisId,
            new AxisDouble(xAxisLegend),
            yAxisId,
            new AxisDouble(yAxisLegend),
            [series]
        );

        IChartRichRelationalModel rich = new ChartRichRelationalModel(
            chartId,
            title,
            description,
            typeId,
            new ChartTypeRichRelationalModel(typeId, typeName),
            xAxisId,
            new AxisRichRelationalModel(xAxisId, xAxisLegend),
            yAxisId,
            new AxisRichRelationalModel(yAxisId, yAxisLegend),
            [series]
        );

        Assert.Equal(
            JsonSerializer.Serialize(rich, _options),
            JsonSerializer.Serialize(plain, _options)
        );
    }

    [Fact]
    public void RoundTripPlainTypeAndAxes()
    {
        Guid typeId = new Guid();
        IString typeName = new RandomString(new Char('a'), new Char('z'));
        Guid xAxisId = new Guid();
        IString xAxisLegend = new RandomString(new Char('a'), new Char('z'));
        Guid yAxisId = new Guid();
        IString yAxisLegend = new RandomString(new Char('a'), new Char('z'));

        IChartRichRelationalModel chart = new ChartRichRelationalModel(
            new Guid(),
            new RandomString(new Char('a'), new Char('z')),
            new RandomString(new Char('a'), new Char('z')),
            typeId,
            new ChartTypeDouble(typeName),
            xAxisId,
            new AxisDouble(xAxisLegend),
            yAxisId,
            new AxisDouble(yAxisLegend),
            []
        );

        IChartRichRelationalModel deserialized =
            JsonSerializer.Deserialize<IChartRichRelationalModel>(
                JsonSerializer.Serialize(chart, _options),
                _options
            )!;

        Assert.True(
            new ChartRichRelationalModelHash(chart).SequenceEqual(
                new ChartRichRelationalModelHash(deserialized)
            )
        );
        Assert.True(
            new ChartTypeRichRelationalModelHash(typeId, typeName).SequenceEqual(
                new ChartTypeRichRelationalModelHash(
                    (IChartTypeRichRelationalModel)deserialized.Type
                )
            )
        );
        Assert.True(
            new AxisRichRelationalModelHash(xAxisId, xAxisLegend).SequenceEqual(
                new AxisRichRelationalModelHash(
                    (IAxisRichRelationalModel)deserialized.XAxis
                )
            )
        );
        Assert.True(
            new AxisRichRelationalModelHash(yAxisId, yAxisLegend).SequenceEqual(
                new AxisRichRelationalModelHash(
                    (IAxisRichRelationalModel)deserialized.YAxis
                )
            )
        );
    }

    [Fact]
    public void WritePlainSeriesThrows()
    {
        Guid typeId = new Guid();
        Guid xAxisId = new Guid();
        Guid yAxisId = new Guid();

        IChartRichRelationalModel chart = new ChartRichRelationalModel(
            new Guid(),
            new RandomString(new Char('a'), new Char('z')),
            new RandomString(new Char('a'), new Char('z')),
            typeId,
            new ChartTypeRichRelationalModel(
                typeId,
                new RandomString(new Char('a'), new Char('z'))
            ),
            xAxisId,
            new AxisRichRelationalModel(
                xAxisId,
                new RandomString(new Char('a'), new Char('z'))
            ),
            yAxisId,
            new AxisRichRelationalModel(
                yAxisId,
                new RandomString(new Char('a'), new Char('z'))
            ),
            [
                new ChartSeriesDouble(
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
            ]
        );

        Assert.Equal(
            "A chart series without an Id cannot be written: "
                + "the series must be an IChartSeriesRichRelationalModel.",
            Assert.Throws<JsonException>(() => JsonSerializer.Serialize(chart, _options))
                .Message
        );
    }
}
