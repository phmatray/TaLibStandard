// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using TechnicalAnalysis.Common;

namespace TechnicalAnalysis.Functions.UnitTests;

public class LiveTests
{
    private const int Bars = 1500;

    public static TheoryData<string, string> Cases
    {
        get
        {
            TheoryData<string, string> cases = [];
            foreach (MethodInfo method in typeof(Live).GetMethods(BindingFlags.Public | BindingFlags.Static).Where(method => method.Name != nameof(Live.Of)))
            {
                foreach (string market in (string[])["wide", "gridded", "flat", "tiny"])
                {
                    cases.Add(method.Name, market);
                }
            }

            return cases;
        }
    }

    // The whole series at once is the reference: it is itself compared with TA-Lib. The Peek at a wild bar before each
    // update shows that it leaves no trace.
    [Theory]
    [MemberData(nameof(Cases))]
    public void Update_GivesTheValuesOfTheWholeSeries(string name, string market)
    {
        LiveBar[] bars = Market(market);
        MethodInfo method = typeof(Live).GetMethod(name)!;
        foreach (int period in (int[])[0, 1, 2, 3, 7, 40])
        {
            object[] options = [.. method.GetParameters().Select((parameter, i) => period == 0 ? parameter.DefaultValue!
                : parameter.DefaultValue is double usual ? (object)(usual * (1.1 + (0.1 * i)))
                : Math.Max(name == "Frama" ? 2 * period : period + (3 * i), Least(method, i)))];
            if (period == 0 || options.Length > 0)
            {
                Compare(name, bars, method.Invoke(null, options)!, options);
            }
        }
    }

    [Fact]
    public void Update_FarFromTheStart_StillGivesTheValuesOfTheWholeSeries()
    {
        LiveBar[] bars = Market("wide", 200_000);
        Compare("Rsi", bars, Live.Rsi(), [14]);
        Compare("BollingerBands", bars, Live.BollingerBands(20), [20, 2.0, 2.0]);
        Compare("Mfi", bars, Live.Mfi(), [14]);
    }

    // The first bars, and the rounding left in a sum when the price stops, differ from one market to the next.
    [Fact]
    public void Update_OnManyMarkets_GivesTheValuesOfTheWholeSeries()
    {
        for (int seed = 0; seed < 60; seed++)
        {
            LiveBar[] bars = Market("flat", 400, seed);
            Compare("Sar", bars[150..], Live.Sar(), [0.02, 0.2]);
            foreach (double start in (double[])[-100, 0, 100])
            {
                Compare("SarExt", bars, Live.SarExt(start, 0.01, 0.03, 0.02, 0.2, 0.01, 0.03, 0.1), [start, 0.01, 0.03, 0.02, 0.2, 0.01, 0.03, 0.1]);
            }

            Compare("HtSine", bars, Live.HtSine(), []);
            Compare("HtTrendMode", bars, Live.HtTrendMode(), []);
            Compare("Mama", bars, Live.Mama(), [0.5, 0.05]);
            Compare("Kvo", bars, Live.Kvo(3, 10, 5), [3, 10, 5]);

            // Prices so far apart that the sums are not exact, then one that stands still.
            Random random = new(seed);
            LiveBar[] rough = [.. Enumerable.Range(0, 80).Select(i => i < 40 ? Math.Exp(8 * random.NextDouble()) : 7).Select(price => new LiveBar(price, price, price, price, 1))];
            Compare("Kama", rough, Live.Kama(10), [10]);
            Compare("Vidya", rough, Live.Vidya(), [12, 9]);
            Compare("Mfi", rough, Live.Mfi(), [14]);
        }
    }

    [Fact]
    public void Update_WithoutAFiniteNumber_ThrowsAndChangesNothing()
    {
        LiveIndicator<double, double> sma = Live.Sma(2);
        sma.Update(1);
        Should.Throw<ArgumentException>(() => sma.Update(double.NaN));
        Should.Throw<ArgumentException>(() => sma.Peek(double.PositiveInfinity));
        sma.Update(3).ShouldBe(2);
        sma.Value.ShouldBe(2);
        Should.Throw<ArgumentException>(() => Live.Atr().Update(new LiveBar(1, double.NaN, 1, 1)));
    }

    [Fact]
    public void Create_WithAPeriodOutOfRange_Throws()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Live.Rsi(1));
        Should.Throw<ArgumentOutOfRangeException>(() => Live.Sma(100_001));
        Should.Throw<ArgumentOutOfRangeException>(() => Live.Macd(12, 26, 0)).ParamName.ShouldBe("signalPeriod");
        Should.Throw<ArgumentOutOfRangeException>(() => Live.Frama(15));
        Should.Throw<ArgumentOutOfRangeException>(() => Live.Ssf(10_001));
        Should.Throw<ArgumentOutOfRangeException>(() => Live.T3(5, 1.1));
        Should.Throw<ArgumentOutOfRangeException>(() => Live.Sar(-0.1));
        Should.Throw<ArgumentOutOfRangeException>(() => Live.SarExt(offsetOnReverse: -0.1));
        Should.Throw<ArgumentOutOfRangeException>(() => Live.Mama(1));
    }

    private static void Compare(string name, LiveBar[] bars, object indicator, object[] options)
    {
        IndicatorResult whole = WholeSeries(name, bars, options);
        whole.RetCode.ShouldBe(RetCode.Success);
        Array[] outputs = Outputs(whole);

        double[] scales = [.. outputs.Select(output => output.Cast<object>().Max(value => Math.Abs(Convert.ToDouble(value, CultureInfo.InvariantCulture))))];
        bool readsPrices = indicator.GetType().GenericTypeArguments[1] == typeof(double);
        MethodInfo update = indicator.GetType().GetMethod("Update")!;
        MethodInfo peek = indicator.GetType().GetMethod("Peek")!;
        object wild = readsPrices ? 1e6 : new LiveBar(5, 1e6, 1e-3, 77, 1e5);
        bool quick = bars.Length > Bars;
        for (int bar = 0; bar < bars.Length; bar++)
        {
            object input = readsPrices ? bars[bar].Close : bars[bar];
            object? forming = null;
            if (!quick)
            {
                peek.Invoke(indicator, [wild]);
                forming = peek.Invoke(indicator, [input]);
            }

            object value = update.Invoke(indicator, [input])!;
            if (!quick)
            {
                value.ShouldBe(forming);
            }

            double[] numbers = value is ITuple tuple ? [.. Enumerable.Range(0, tuple.Length).Select(i => Convert.ToDouble(tuple[i], CultureInfo.InvariantCulture))] : [Convert.ToDouble(value, CultureInfo.InvariantCulture)];
            numbers.Length.ShouldBe(outputs.Length);
            for (int i = 0; i < numbers.Length; i++)
            {
                string where = $"{name}({string.Join(", ", options)}) output {i} at bar {bar}";
                if (bar < whole.BegIdx || whole.NBElement == 0)
                {
                    (double.IsNaN(numbers[i]) || (name is "Supertrend" or "Fractal" or "HtTrendMode" && numbers[i] == 0)).ShouldBeTrue(where);
                }
                else
                {
                    double expected = Convert.ToDouble(((IList)outputs[i])[bar - whole.BegIdx], CultureInfo.InvariantCulture);
                    numbers[i].ShouldBe(expected, 1e-11 * scales[i], where);
                }
            }
        }
    }

    // The smallest number of bars that the option accepts.
    private static int Least(MethodInfo method, int option)
    {
        object[] options = [.. method.GetParameters().Select(parameter => parameter.DefaultValue!)];
        for (int least = 0; ; least++)
        {
            options[option] = least;
            try
            {
                method.Invoke(null, options);
                return least;
            }
            catch (TargetInvocationException exception) when (exception.InnerException is ArgumentOutOfRangeException)
            {
            }
        }
    }

    private static double[]? Input(LiveBar[] bars, string parameter) => parameter switch
    {
        "open" => [.. bars.Select(bar => bar.Open)],
        "real" or "close" => [.. bars.Select(bar => bar.Close)],
        "high" => [.. bars.Select(bar => bar.High)],
        "low" => [.. bars.Select(bar => bar.Low)],
        "volume" => [.. bars.Select(bar => bar.Volume)],
        _ => null
    };

    private static IndicatorResult WholeSeries(string name, LiveBar[] bars, object[] options)
    {
        MethodInfo method = typeof(TAMath).GetMethods()
            .Where(method => method.Name == name && method.GetParameters()[0].ParameterType == typeof(int) && method.GetParameters()[2].ParameterType == typeof(double[]))
            .OrderByDescending(method => method.GetParameters().Count(parameter => parameter.ParameterType.IsArray))
            .ThenByDescending(method => method.GetParameters().Length)
            .First();
        Queue<object> remaining = new(options);
        return (IndicatorResult)method.Invoke(null, [0, bars.Length - 1, .. method.GetParameters().Skip(2).Select(parameter =>
            Input(bars, parameter.Name!) ?? (parameter.ParameterType == typeof(MAType) || (name == "Alligator" && parameter.Name!.EndsWith("Shift", StringComparison.Ordinal)) ? parameter.DefaultValue! : remaining.Dequeue()))])!;
    }

    // In the order of the constructor, which is that of the outputs of TA-Lib.
    private static Array[] Outputs(IndicatorResult result)
        => [.. result.GetType().GetConstructors()[0].GetParameters().Where(parameter => parameter.ParameterType.IsArray)
            .Select(parameter => (Array)result.GetType().GetProperties()
                .Single(property => property.PropertyType.IsArray && property.Name.Equals(parameter.Name, StringComparison.OrdinalIgnoreCase)).GetValue(result)!)];

    internal static LiveBar[] Market(string kind, int count = Bars, int seed = 11)
    {
        Random random = new(seed);
        double close = 100;
        LiveBar[] bars = new LiveBar[count];
        for (int i = 0; i < count; i++)
        {
            double open = close;
            close *= 1 + ((random.NextDouble() - 0.5) * 0.04);
            double high = Math.Max(open, close) * (1 + (random.NextDouble() * 0.01));
            double low = Math.Min(open, close) * (1 - (random.NextDouble() * 0.01));
            double volume = random.Next(1, 9000);
            bars[i] = kind switch
            {
                "gridded" => new LiveBar(Math.Round(open), Math.Round(high), Math.Round(low), Math.Round(close), volume % 5),
                "flat" => i % 300 < 150 ? new LiveBar(50, 50, 50, 50, volume) : new LiveBar(open, high, low, close, volume),
                "tiny" => new LiveBar(open * 1e-7, high * 1e-7, low * 1e-7, close * 1e-7, volume),
                _ => new LiveBar(open, high, low, close, volume)
            };
        }

        return bars;
    }
}
