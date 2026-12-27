// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Collections;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using TechnicalAnalysis.Common;

namespace TechnicalAnalysis.Functions.UnitTests;

public class LiveOfTests
{
    private const int Bars = 1200;

    // Every indicator is either followed, with the values of the whole series, or refused.
    [Theory]
    [InlineData("wide", 1)]
    [InlineData("wide", 3)]
    [InlineData("gridded", 1)]
    [InlineData("flat", 1)]
    public void Of_EveryIndicator_GivesTheValuesOfTheWholeSeriesOrRefuses(string market, int factor)
    {
        LiveBar[] bars = LiveTests.Market(market, Bars);
        Prices prices = new([.. bars.Select(bar => bar.Open)], [.. bars.Select(bar => bar.High)], [.. bars.Select(bar => bar.Low)], [.. bars.Select(bar => bar.Close)], [.. bars.Select(bar => bar.Volume)]);
        List<string> followed = [];
        List<string> refused = [];
        List<string> wrong = [];
        foreach (MethodInfo method in typeof(PriceIndicators).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        {
            ParameterInfo[] parameters = method.GetParameters();
            MethodInfo? of = typeof(Live).GetMethods()
                .SingleOrDefault(of => of.Name == nameof(Live.Of) && of.GetParameters()[0].ParameterType.GenericTypeArguments[1] == method.ReturnType);
            if (of is null || parameters.Skip(1).Any(parameter => !parameter.HasDefaultValue))
            {
                continue;
            }

            ParameterExpression argument = Expression.Parameter(typeof(Prices));
            Delegate indicator = Expression.Lambda(
                Expression.Call(method, [argument, .. parameters.Skip(1).Select(parameter => Expression.Constant(
                    parameter.DefaultValue is int period && parameter.ParameterType == typeof(int) ? period * factor : parameter.DefaultValue, parameter.ParameterType))]),
                argument).Compile();
            object live;
            try
            {
                live = of.Invoke(null, [indicator])!;
            }
            catch (TargetInvocationException exception) when (exception.InnerException is ArgumentException { ParamName: "indicator" })
            {
                refused.Add(method.Name);
                continue;
            }

            followed.Add(method.Name);
            string? difference = Difference(live, bars, Series(indicator.DynamicInvoke(prices)!));
            if (difference is not null)
            {
                wrong.Add($"{method.Name}: {difference}");
            }
        }

        wrong.ShouldBeEmpty();
        followed.Count.ShouldBeGreaterThan(80);
        followed.ShouldContain("LinearReg");
        followed.ShouldContain("Ichimoku");
        refused.ShouldContain("Ema");
        refused.ShouldContain("Sar");
        refused.ShouldContain("ZigZag");
        refused.ShouldContain("CumSum");
        refused.ShouldContain("Crsi");
    }

    [Fact]
    public void Of_BeforeTheFirstValue_IsNaN()
    {
        Live.Of(prices => prices.LinearReg(14)).Value.ShouldBe(double.NaN);
        Live.Of(prices => prices.Aroon(14)).Update(new LiveBar(1, 1, 1, 1)).ShouldBe((double.NaN, double.NaN));
    }

    [Fact]
    public void Of_AnIndicatorItCannotFollow_Throws()
    {
        Should.Throw<ArgumentException>(() => Live.Of(prices => prices.Rsi(14))).Message.ShouldContain("since the first one");
        Should.Throw<ArgumentException>(() => Live.Of(prices => [.. prices.Close.Select(_ => double.NaN)])).Message.ShouldContain("no value");
        Should.Throw<ArgumentException>(() => Live.Of(prices => prices.LinearReg(0)));
        Should.Throw<ArgumentNullException>(() => Live.Of((Func<Prices, double[]>)null!));
    }

    private static string? Difference(object live, LiveBar[] bars, IList[] whole)
    {
        MethodInfo update = live.GetType().GetMethod("Update")!;
        MethodInfo peek = live.GetType().GetMethod("Peek")!;
        for (int bar = 0; bar < bars.Length; bar++)
        {
            peek.Invoke(live, [new LiveBar(5, 1e6, 1e-3, 77, 1e5)]);
            object value = update.Invoke(live, [bars[bar]])!;
            double[] numbers = value is ITuple tuple ? [.. Enumerable.Range(0, tuple.Length).Select(i => (double)tuple[i]!)] : [(double)value];
            double[] expected = [.. whole.Select(output => Convert.ToDouble(output[bar], CultureInfo.InvariantCulture))];

            // Until every output has a value, there is none.
            bool ready = !expected.Any(double.IsNaN);
            for (int i = 0; i < numbers.Length; i++)
            {
                if (ready ? !numbers[i].Equals(expected[i]) && !(Math.Abs(numbers[i] - expected[i]) <= 1e-7 * Math.Max(1.0, Math.Abs(expected[i]))) : !double.IsNaN(numbers[i]))
                {
                    return $"output {i} at bar {bar} is {numbers[i]:R}, not {expected[i]:R}";
                }
            }
        }

        return null;
    }

    private static IList[] Series(object value)
        => value is ITuple tuple ? [.. Enumerable.Range(0, tuple.Length).Select(i => (IList)tuple[i]!)] : [(IList)value];
}
