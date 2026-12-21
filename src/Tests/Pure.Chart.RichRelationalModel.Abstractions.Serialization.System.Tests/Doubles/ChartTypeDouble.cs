using Pure.Chart.Model.Abstractions;
using Pure.Primitives.Abstractions.String;

namespace Pure.Chart.RichRelationalModel.Abstractions.Serialization.System.Tests.Doubles;

internal sealed record ChartTypeDouble : IChartType
{
    public ChartTypeDouble(IString name)
    {
        Name = name;
    }

    public IString Name { get; }
}
