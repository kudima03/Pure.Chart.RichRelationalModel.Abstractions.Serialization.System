using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;

namespace Pure.Chart.RichRelationalModel.Abstractions.Serialization.System.Tests.Doubles;

internal sealed record ChartSeriesRichRelationalModelDouble
    : IChartSeriesRichRelationalModel
{
    public ChartSeriesRichRelationalModelDouble(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
    {
        Id = id;
        ChartId = chartId;
        Legend = legend;
        XAxisSource = xAxisSource;
        YAxisSource = yAxisSource;
        LineType = lineType;
        Color = color;
    }

    public IGuid Id { get; }

    public IGuid ChartId { get; }

    public IString Legend { get; }

    public IString XAxisSource { get; }

    public IString YAxisSource { get; }

    public IString LineType { get; }

    public IString Color { get; }
}
