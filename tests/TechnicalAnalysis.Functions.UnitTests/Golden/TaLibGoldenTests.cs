// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace TechnicalAnalysis.Functions.UnitTests.Golden;

/// <summary>
/// Compares every public function with the values TA-Lib C gives for the same bars (golden.json, written by generate.py).
/// </summary>
public class TaLibGoldenTests
{
    private const double Tolerance = 1e-8;

    private static readonly JsonElement s_golden = JsonDocument
        .Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "golden.json"))).RootElement;

    private static readonly ILookup<string, MethodInfo> s_methods = new[] { typeof(TAMath), typeof(Candles.TACandle) }
        .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        .Select(method => method.IsGenericMethodDefinition ? method.MakeGenericMethod(typeof(double)) : method)
        .Where(method => method.GetParameters().Any(p => p.ParameterType == typeof(double[])))
        .ToLookup(method => method.Name, StringComparer.OrdinalIgnoreCase);

    // Ours follows another algorithm than TA_ZIGZAG.
    private static readonly string[] s_ownAlgorithm = ["ZigZag"];

    // Their phase is the arctangent of two sums over a cycle. Once the price has stood still for a cycle, both sums are
    // zero plus rounding noise, so the phase depends on the last bit of the platform's sine, in TA-Lib as well.
    private static readonly string[] s_needsMovingPrice = ["HtDcPhase", "HtSine", "HtTrendMode"];

    public static TheoryData<int, string> Cases()
    {
        TheoryData<int, string> data = [];
        int index = 0;
        foreach (JsonElement test in s_golden.GetProperty("cases").EnumerateArray())
        {
            string function = test.GetProperty("function").GetString()!;
            if (s_methods.Contains(function) && !s_ownAlgorithm.Contains(function, StringComparer.OrdinalIgnoreCase))
            {
                data.Add(index, $"{function} {test.GetProperty("options")} {test.GetProperty("market")}");
            }

            index++;
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesTaLib(int index, string name)
    {
        JsonElement test = s_golden.GetProperty("cases")[index];
        JsonElement market = s_golden.GetProperty("markets").GetProperty(test.GetProperty("market").GetString()!);
        double[][] inputs = [.. test.GetProperty("inputs").EnumerateArray()
            .Select(input => market.GetProperty(input.GetString()!).Deserialize<double[]>()!)];
        double[] options = test.GetProperty("options").Deserialize<double[]>()!;
        string function = test.GetProperty("function").GetString()!;
        bool needsMovingPrice = s_needsMovingPrice.Contains(function, StringComparer.OrdinalIgnoreCase);

        object result = Call(function, inputs, options);

        IndicatorResult head = result.ShouldBeAssignableTo<IndicatorResult>()!;
        head.RetCode.ShouldBe(RetCode.Success, name);
        Dictionary<string, double[]> actual = Outputs(result);
        JsonProperty[] expected = [.. test.GetProperty("outputs").EnumerateObject()];
        actual.Count.ShouldBe(expected.Length, name);

        foreach (JsonProperty output in expected)
        {
            double[] values = expected.Length == 1 ? actual.Values.Single() : actual[output.Name];
            Compare(
                output.Value,
                values,
                head,
                inputs[0].Length,
                bar => needsMovingPrice && StoodStill(inputs[0], bar),
                $"{name}, {output.Name}");
        }
    }

    /// <summary>No look-ahead: a value does not change when later bars arrive.</summary>
    [Theory]
    [MemberData(nameof(Cases))]
    public void DoesNotDependOnLaterBars(int index, string name)
    {
        JsonElement test = s_golden.GetProperty("cases")[index];
        JsonElement market = s_golden.GetProperty("markets").GetProperty(test.GetProperty("market").GetString()!);
        double[][] inputs = [.. test.GetProperty("inputs").EnumerateArray()
            .Select(input => market.GetProperty(input.GetString()!).Deserialize<double[]>()!)];
        double[] options = test.GetProperty("options").Deserialize<double[]>()!;
        string function = test.GetProperty("function").GetString()!;
        object full = Call(function, inputs, options);

        for (int bars = 1; bars < inputs[0].Length; bars += 37)
        {
            object past = Call(function, [.. inputs.Select(input => input[..bars])], options);
            IndicatorResult head = (IndicatorResult)past;

            foreach ((string output, double[] values) in Outputs(past))
            {
                values[..head.NBElement].ShouldBe(
                    Outputs(full)[output][..head.NBElement], $"{name}, {output}, after {bars} bars");
            }
        }
    }

    [Fact]
    public void EveryFunctionOfTaLibIsHere()
    {
        HashSet<string> covered = [.. s_golden.GetProperty("cases").EnumerateArray()
            .Select(test => test.GetProperty("function").GetString()!.ToUpperInvariant())];
        HashSet<string> ours = [.. s_methods.Select(group => group.Key.ToUpperInvariant())];

        ours.Except(covered).ShouldBeEmpty("functions without reference values");
        covered.Except(ours).ShouldBeEmpty("functions of TA-Lib that this library lacks");
    }

    private static object Call(string function, double[][] inputs, double[] options)
    {
        MethodInfo method = s_methods[function].Single(candidate =>
            candidate.GetParameters().Count(p => p.ParameterType == typeof(double[])) == inputs.Length
            && candidate.GetParameters().Length == 2 + inputs.Length + options.Length);

        int input = 0;
        int option = 0;
        object[] arguments = [.. method.GetParameters().Select((parameter, position) => position switch
        {
            0 => 0,
            1 => inputs[0].Length - 1,
            _ when parameter.ParameterType == typeof(double[]) => inputs[input++],
            _ when parameter.ParameterType.IsEnum => Enum.ToObject(parameter.ParameterType, (int)options[option++]),
            _ => Convert.ChangeType(options[option++], parameter.ParameterType, CultureInfo.InvariantCulture)
        })];

        return method.Invoke(null, arguments)!;
    }

    // By TA-Lib's output name: RealUpperBand is upperband, MacdValue is macd.
    private static Dictionary<string, double[]> Outputs(object result)
        => result.GetType().GetProperties()
            .Where(property => property.PropertyType.IsArray)
            .ToDictionary(
                property => property.Name.Replace("Real", "").Replace("Value", "").ToLowerInvariant(),
                property => property.GetValue(result) switch
                {
                    int[] integers => [.. integers.Select(value => (double)value)],
                    object reals => (double[])reals,
                    _ => []
                });

    private static bool StoodStill(double[] price, int bar)
        => bar >= 19 && price.AsSpan(bar - 19, 20).IndexOfAnyExcept(price[bar]) < 0;

    private static void Compare(
        JsonElement expected, double[] actual, IndicatorResult result, int bars, Func<int, bool> skip, string name)
    {
        bool sparse = expected.EnumerateObject().All(pair => !pair.Value.GetRawText().Contains('.'));
        Dictionary<int, double> values = expected.EnumerateObject()
            .ToDictionary(pair => int.Parse(pair.Name, CultureInfo.InvariantCulture), pair => pair.Value.GetDouble());
        double scale = values.Values.Select(Math.Abs).DefaultIfEmpty(1).Max();

        (result.BegIdx + result.NBElement).ShouldBe(bars, $"{name}: the last value belongs to the last bar");
        if (!sparse)
        {
            // TA-Lib gives NaN or an infinity where a value is undefined, such as the kurtosis of a price that does not move.
            int undefined = actual.TakeWhile(value => !double.IsFinite(value)).Count();
            (result.BegIdx + undefined).ShouldBe(values.Keys.Min(), $"{name}: first bar with a value");
        }

        for (int bar = result.BegIdx; bar < bars; bar++)
        {
            if (skip(bar))
            {
                continue;
            }

            double value = actual[bar - result.BegIdx];
            if (values.TryGetValue(bar, out double reference))
            {
                Math.Abs(value - reference).ShouldBeLessThanOrEqualTo(
                    Tolerance * scale, $"{name}: bar {bar} is {value}, TA-Lib gives {reference}");
            }
            else if (sparse)
            {
                value.ShouldBe(0, $"{name}: bar {bar}");
            }
        }
    }
}
