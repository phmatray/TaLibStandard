// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Common;

namespace TechnicalAnalysis.Functions.UnitTests;

// As in TA-Lib, the output may be one of the inputs.
public class InPlaceTests
{
    private const int Last = 299;
    private const int Period = 7;

    private delegate RetCode Calculation(double[] high, double[] low, double[] close, ref double[] output);

    [Fact]
    public void Output_ThatIsAnInput_HoldsTheSameValues()
    {
        int begin = 0;
        int count = 0;
        double[] other = new double[Last + 1];
        Dictionary<string, Calculation> calculations = new()
        {
            ["MidPoint"] = (_, _, close, ref output) => TAFunc.MidPoint(0, Last, close, Period, ref begin, ref count, ref output),
            ["MidPrice"] = (high, low, _, ref output) => TAFunc.MidPrice(0, Last, high, low, Period, ref begin, ref count, ref output),
            ["MinMax, minimum"] = (_, _, close, ref output) => TAFunc.MinMax(0, Last, close, Period, ref begin, ref count, ref output, ref other),
            ["MinMax, maximum"] = (_, _, close, ref output) => TAFunc.MinMax(0, Last, close, Period, ref begin, ref count, ref other, ref output),
            ["WillR"] = (high, low, close, ref output) => TAFunc.WillR(0, Last, high, low, close, Period, ref begin, ref count, ref output),
            ["Variance"] = (_, _, close, ref output) => TAFunc.Variance(0, Last, close, Period, 1.0, ref begin, ref count, ref output),
            ["Correl"] = (high, low, _, ref output) => TAFunc.Correl(0, Last, high, low, Period, ref begin, ref count, ref output),
            ["PlusDM"] = (high, low, _, ref output) => TAFunc.PlusDM(0, Last, high, low, Period, ref begin, ref count, ref output),
            ["MinusDM"] = (high, low, _, ref output) => TAFunc.MinusDM(0, Last, high, low, 1, ref begin, ref count, ref output),
            ["Trix"] = (_, _, close, ref output) => TAFunc.Trix(0, Last, close, Period, ref begin, ref count, ref output),
            ["Stoch, slow K"] = (high, low, close, ref output) => TAFunc.Stoch(0, Last, high, low, close, 5, 3, MAType.Sma, 3, MAType.Sma, ref begin, ref count, ref output, ref other),
            ["Stoch, slow D"] = (high, low, close, ref output) => TAFunc.Stoch(0, Last, high, low, close, 5, 3, MAType.Sma, 3, MAType.Sma, ref begin, ref count, ref other, ref output),
            ["StochF, fast K"] = (high, low, close, ref output) => TAFunc.StochF(0, Last, high, low, close, 5, 3, MAType.Sma, ref begin, ref count, ref output, ref other),
            ["StochF, fast D"] = (high, low, close, ref output) => TAFunc.StochF(0, Last, high, low, close, 5, 3, MAType.Sma, ref begin, ref count, ref other, ref output),
            ["AroonOsc"] = (high, low, close, ref output) => TAFunc.AroonOsc(0, Last, high, low, Period, ref begin, ref count, ref output),
            ["Aroon, down"] = (high, low, close, ref output) => TAFunc.Aroon(0, Last, high, low, Period, ref begin, ref count, ref output, ref other),
            ["Aroon, up"] = (high, low, close, ref output) => TAFunc.Aroon(0, Last, high, low, Period, ref begin, ref count, ref other, ref output),
            ["Cci"] = (high, low, close, ref output) => TAFunc.Cci(0, Last, high, low, close, Period, ref begin, ref count, ref output),
            ["Bop"] = (high, low, close, ref output) => TAFunc.Bop(0, Last, low, high, low, close, ref begin, ref count, ref output),
            ["UltOsc"] = (high, low, close, ref output) => TAFunc.UltOsc(0, Last, high, low, close, 3, 5, Period, ref begin, ref count, ref output),
        };

        foreach ((string name, Calculation calculate) in calculations)
        {
            double[] expected = new double[Last + 1];
            double[][] prices = Prices();
            calculate(prices[0], prices[1], prices[2], ref expected).ShouldBe(RetCode.Success);
            double[] expectedOther = [.. other];
            for (int input = 0; input < 3; input++)
            {
                prices = Prices();
                calculate(prices[0], prices[1], prices[2], ref prices[input]).ShouldBe(RetCode.Success);
                prices[input][..count].ShouldBe(expected[..count], $"{name}, output in input {input}");
                other[..count].ShouldBe(expectedOther[..count], $"{name}, other output, with input {input}");
            }
        }
    }

    private static double[][] Prices()
    {
        Random random = new(1);
        double[] close = [.. Enumerable.Range(0, Last + 1).Select(_ => 100 + (10 * random.NextDouble()))];
        return [[.. close.Select(price => price + random.NextDouble())], [.. close.Select(price => price - random.NextDouble())], close];
    }
}
