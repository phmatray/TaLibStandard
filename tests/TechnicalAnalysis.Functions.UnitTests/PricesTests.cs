// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Reflection;
using System.Runtime.CompilerServices;
using TechnicalAnalysis.Common;

namespace TechnicalAnalysis.Functions.UnitTests;

public class PricesTests
{
    // Not one value for each bar of a market: calculator functions, positions of a bar, a period for each bar.
    private static readonly string[] s_notOnPrices =
    [
        "Acos", "Add", "Asin", "Atan", "Ceil", "Cos", "Cosh", "Div", "Exp", "Floor", "Ln", "Log10", "Mult", "Sin", "Sinh", "Sqrt",
        "Sub", "Tan", "Tanh", "MaxIndex", "MinIndex", "MinMaxIndex", "MovingAverageVariablePeriod"
    ];

    private static readonly Prices s_bars = Market(400);

    public static TheoryData<string> Functions => [.. OnArrays().Select(method => method.Name).Distinct()];

    [Theory]
    [MemberData(nameof(Functions))]
    public void EachFunction_OnPrices_GivesTheValuesOfTheArrays(string name)
    {
        MethodInfo[] onPrices = [.. typeof(PriceIndicators).GetMethods().Where(method => method.Name == name)];
        onPrices.ShouldNotBeEmpty();
        foreach (MethodInfo method in onPrices)
        {
            string[] options = [.. method.GetParameters().Skip(1).Select(Name)];
            object?[] arguments = [.. method.GetParameters().Skip(1).Select(Argument)];
            MethodInfo onArrays = OnArrays().Where(candidate => candidate.Name == name)
                .Where(candidate => candidate.GetParameters().Skip(2).Where(parameter => Input(parameter.Name!) is null).Select(Name).SequenceEqual(options))
                .MaxBy(candidate => candidate.GetParameters().Length)!;
            Queue<object?> remaining = new(arguments);
            IndicatorResult expected = (IndicatorResult)onArrays.Invoke(
                null, [0, s_bars.Count - 1, .. onArrays.GetParameters().Skip(2).Select(parameter => Input(parameter.Name!) ?? remaining.Dequeue())])!;
            expected.RetCode.ShouldBe(RetCode.Success);

            object actual = method.Invoke(null, [s_bars, .. arguments])!;
            Array[] outputs = actual is ITuple tuple ? [.. Enumerable.Range(0, tuple.Length).Select(i => (Array)tuple[i]!)] : [(Array)actual];
            Array[] raw = [.. expected.GetType().GetProperties().Where(property => property.PropertyType.IsArray).Select(property => (Array)property.GetValue(expected)!)];
            outputs.Length.ShouldBe(raw.Length);
            foreach (Array output in outputs)
            {
                output.Length.ShouldBe(s_bars.Count);
                raw.ShouldContain(values => SameValues(expected, values, output));
            }
        }
    }

    [Fact]
    public void Outputs_AreOnTheBars()
    {
        double[] rsi = s_bars.Rsi(14);
        (double[] macd, double[] signal, double[] histogram) = s_bars.Macd();

        rsi[13].ShouldBe(double.NaN);
        rsi[14].ShouldBe(TAMath.Rsi(0, 399, s_bars.Close, 14).Real[0]);
        histogram[399].ShouldBe(macd[399] - signal[399], 1e-12);
        (rsi[0] > 70 || rsi[0] < 30).ShouldBeFalse();
    }

    [Fact]
    public void ShortSeries_HasNoValue()
        => Market(5).Rsi(14).ShouldAllBe(value => double.IsNaN(value));

    [Fact]
    public void WrongUse_Throws()
    {
        Should.Throw<ArgumentException>(() => s_bars.Rsi(0));
        Should.Throw<ArgumentException>(() => new Prices([]).Rsi(14));
        Should.Throw<InvalidOperationException>(() => new Prices(s_bars.Close).Atr(14)).Message.ShouldContain("high prices");
        Should.Throw<ArgumentException>(() => new Prices([1, 2], [1, 2], [1], [1, 2]));
        Should.Throw<ArgumentException>(() => s_bars.Correl([1, 2, 3]));
    }

    [Fact]
    public void From_ReadsAnyType()
    {
        (decimal O, decimal H, decimal L, decimal C, long V)[] quotes = [(1.5m, 3, 1, 2, 10), (2, 4, 1.25m, 3, 20)];

        Prices prices = Prices.From(quotes, q => q.O, q => q.H, q => q.L, q => q.C, q => q.V);

        prices.Open.ShouldBe([1.5, 2]);
        prices.High.ShouldBe([3, 4]);
        prices.Low.ShouldBe([1, 1.25]);
        prices.Close.ShouldBe([2, 3]);
        prices.Volume.ShouldBe([10, 20]);
    }

    private static MethodInfo[] OnArrays()
        => [.. typeof(TAMath).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.GetParameters() is { Length: > 2 } parameters && parameters[0].ParameterType == typeof(int) && parameters[2].ParameterType == typeof(double[]))
            .Where(method => !s_notOnPrices.Contains(method.Name))
            .GroupBy(method => method.Name)
            .SelectMany(overloads => overloads.Where(method => Arrays(method) == overloads.Max(Arrays)))];

    private static int Arrays(MethodInfo method) => method.GetParameters().Count(parameter => parameter.ParameterType.IsArray);

    private static string Name(ParameterInfo parameter) => parameter.Name == "real1" ? "other" : parameter.Name!;

    private static double[]? Input(string name) => name switch
    {
        "open" => s_bars.Open,
        "high" => s_bars.High,
        "low" => s_bars.Low,
        "close" or "real" or "real0" => s_bars.Close,
        "volume" => s_bars.Volume,
        _ => null
    };

    private static object? Argument(ParameterInfo parameter)
        => parameter.HasDefaultValue ? Type.GetTypeCode(parameter.ParameterType) == TypeCode.Int32 && parameter.ParameterType.IsEnum
                ? Enum.ToObject(parameter.ParameterType, parameter.DefaultValue!) : parameter.DefaultValue
            : parameter.ParameterType == typeof(double[]) ? s_bars.Open
            : parameter.ParameterType == typeof(int) ? 9
            : parameter.ParameterType == typeof(double) ? 0.3
            : Activator.CreateInstance(parameter.ParameterType);

    private static bool SameValues(IndicatorResult result, Array values, Array output)
        => values.GetType() == output.GetType() && Enumerable.Range(0, output.Length).All(bar =>
            Equals(output.GetValue(bar), bar < result.BegIdx || bar >= result.BegIdx + result.NBElement
                ? output is double[] ? double.NaN : (object)0
                : values.GetValue(bar - result.BegIdx)));

    private static Prices Market(int count)
    {
        Random random = new(7);
        double[] open = new double[count], high = new double[count], low = new double[count], close = new double[count], volume = new double[count];
        double price = 100;
        for (int i = 0; i < count; i++)
        {
            open[i] = price;
            price *= 1 + ((random.NextDouble() - 0.5) * 0.04);
            close[i] = price;
            high[i] = Math.Max(open[i], price) * (1 + (random.NextDouble() * 0.01));
            low[i] = Math.Min(open[i], price) * (1 - (random.NextDouble() * 0.01));
            volume[i] = random.Next(1000, 9000);
        }

        return new Prices(open, high, low, close, volume);
    }
}
