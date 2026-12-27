// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions.UnitTests;

public class SinglePassTests
{
    private static readonly double[] s_close = [100, 101, 99, 103, 104, 102, 105, 107, 106, 108, 110, 109, 111, 115, 112, 113];

    [Fact]
    public void Macd_WithASignalOfOneBar_IsItsOwnSignal()
    {
        MacdResult macd = TAMath.Macd(0, s_close.Length - 1, s_close, 3, 6, 1);

        // As TA-Lib 0.8.4. It used to throw: the lookback of a one-bar average was -1.
        macd.BegIdx.ShouldBe(5);
        macd.BegIdx.ShouldBe(TAFunc.MacdLookback(3, 6, 1));
        macd.NBElement.ShouldBe(11);
        macd.MacdValue[2].ShouldBe(1.714286, 1e-6);
        macd.MacdSignal.ShouldBe(macd.MacdValue);
    }

    [Fact]
    public void Trix_OfOneBar_IsTheRateOfChange()
    {
        TrixResult trix = TAMath.Trix(0, s_close.Length - 1, s_close, 1);

        trix.BegIdx.ShouldBe(1);
        trix.NBElement.ShouldBe(15);
        trix.Real[0].ShouldBe(1.0, 1e-9);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(20)]
    public void Variance_KeepsItsDigits_AfterASpike(int period)
    {
        Random random = new(1);
        double[] values = [.. Enumerable.Range(0, 20_000).Select(i => (i % 997 == 500 ? 1e7 : 100) + random.NextDouble())];

        VarianceResult actual = TAMath.Variance(0, values.Length - 1, values, period, 1);

        for (int i = 0; i < actual.NBElement; i++)
        {
            double[] window = values[i..(i + period)];
            double mean = window.Average();
            double expected = window.Sum(x => (x - mean) * (x - mean)) / period;
            actual.Real[i].ShouldBe(expected, expected * 1e-6);
        }
    }

    [Theory]
    [InlineData(2)]
    [InlineData(14)]
    [InlineData(51)]
    public void LinearRegressions_FourWindowsAtATime_MatchTheProvedOneToTheLastBit(int period)
    {
        Random random = new(1);
        double[] values = [.. Enumerable.Range(0, 300).Select(_ => 100 * random.NextDouble())];
        double[][] together =
        [
            TAMath.LinearReg(values, period).Real, TAMath.LinearRegSlope(values, period).Real,
            TAMath.LinearRegIntercept(values, period).Real, TAMath.LinearRegAngle(values, period).Real, TAMath.Tsf(values, period).Real
        ];

        for (int bar = period - 1; bar < values.Length; bar++)
        {
            // A single bar goes through the proved sums.
            double[] alone =
            [
                TAMath.LinearReg(bar, bar, values, period).Real[0], TAMath.LinearRegSlope(bar, bar, values, period).Real[0],
                TAMath.LinearRegIntercept(bar, bar, values, period).Real[0], TAMath.LinearRegAngle(bar, bar, values, period).Real[0],
                TAMath.Tsf(bar, bar, values, period).Real[0]
            ];

            together.Select(results => results[bar - period + 1]).ShouldBe(alone);
        }
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(14, false)]
    [InlineData(14, true)]
    [InlineData(299, false)]
    public void Extremes_MatchTheProvedSearch(int period, bool withNaN)
    {
        Random random = new(1);
        double[] values = [.. Enumerable.Range(0, 300).Select(_ => withNaN && random.Next(20) == 0 ? double.NaN : random.Next(-9, 10))];

        // MaxIndex and MinIndex go through the search that Probatum proves.
        double[] highest = [.. TAMath.MaxIndex(values, period).Integers.Take(301 - period).Select(bar => values[bar])];
        double[] lowest = [.. TAMath.MinIndex(values, period).Integers.Take(301 - period).Select(bar => values[bar])];

        TAMath.Max(values, period).Real.Take(highest.Length).ShouldBe(highest);
        TAMath.Min(values, period).Real.Take(lowest.Length).ShouldBe(lowest);
        TAMath.MinMax(values, period).Max.Take(highest.Length).ShouldBe(highest);
        TAMath.MinMax(values, period).Min.Take(lowest.Length).ShouldBe(lowest);
    }

    [Fact]
    public void Elementwise_SeveralBarsAtATimeGiveTheBitsOfOneBar()
    {
        Random random = new(1);
        double[][] x = [.. Enumerable.Range(0, 4).Select(_ => Enumerable.Range(0, 101).Select(_ => 200 * (random.NextDouble() - 0.3)).ToArray())];
        x[0][7] = double.NaN;
        x[1][9] = 0;
        Func<int, int, double[]>[] functions =
        [
            (s, e) => TAMath.Add(s, e, x[0], x[1]).Real, (s, e) => TAMath.Sub(s, e, x[0], x[1]).Real,
            (s, e) => TAMath.Mult(s, e, x[0], x[1]).Real, (s, e) => TAMath.Div(s, e, x[0], x[1]).Real,
            (s, e) => TAMath.Ceil(s, e, x[0]).Real, (s, e) => TAMath.Floor(s, e, x[0]).Real, (s, e) => TAMath.Sqrt(s, e, x[0]).Real,
            (s, e) => TAMath.Mom(s, e, x[0], 5).Real, (s, e) => TAMath.MedPrice(s, e, x[0], x[1]).Real,
            (s, e) => TAMath.TypPrice(s, e, x[0], x[1], x[2]).Real, (s, e) => TAMath.WclPrice(s, e, x[0], x[1], x[2]).Real,
            (s, e) => TAMath.AvgPrice(s, e, x[0], x[1], x[2], x[3]).Real
        ];

        foreach (Func<int, int, double[]> function in functions)
        {
            double[] together = function(6, 100);
            for (int bar = 6; bar <= 100; bar++)
            {
                double alone = function(bar, bar)[0];
                (double.IsNaN(alone) ? double.IsNaN(together[bar - 6]) : BitConverter.DoubleToInt64Bits(together[bar - 6]) == BitConverter.DoubleToInt64Bits(alone))
                    .ShouldBeTrue($"bar {bar}: {together[bar - 6]:R} instead of {alone:R}");
            }
        }
    }
}
