using Pure.Chart.Model.Abstractions;
using Pure.Primitives.Abstractions.String;

namespace Pure.Chart.RichRelationalModel.Abstractions.Serialization.System.Tests.Doubles;

internal sealed record AxisDouble : IAxis
{
    public AxisDouble(IString legend)
    {
        Legend = legend;
    }

    public IString Legend { get; }
}
