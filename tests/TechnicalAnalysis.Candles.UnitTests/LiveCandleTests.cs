// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Reflection;
using Pattern = System.Func<int, int, double[], double[], double[], double[], TechnicalAnalysis.Common.CandleIndicatorResult>;

namespace TechnicalAnalysis.Candles.UnitTests;

public class LiveCandleTests
{
    private static readonly LiveBar[] s_bars = Market(1_500_000);
    private static readonly double[] s_open = [.. s_bars.Select(bar => bar.Open)];
    private static readonly double[] s_high = [.. s_bars.Select(bar => bar.High)];
    private static readonly double[] s_low = [.. s_bars.Select(bar => bar.Low)];
    private static readonly double[] s_close = [.. s_bars.Select(bar => bar.Close)];

    public static TheoryData<string> Names => [.. Patterns.Select(method => method.Name)];

    private static IEnumerable<MethodInfo> Patterns => typeof(TACandle).GetMethods(BindingFlags.Public | BindingFlags.Static)
        .Where(method => method.IsGenericMethod && method.GetParameters().Length == 6);

    [Fact]
    public void Names_AreAllThePatterns() => Names.Count.ShouldBe(61);

    [Theory]
    [MemberData(nameof(Names))]
    public void Update_GivesTheValuesOfTheWholeSeries(string name)
    {
        Pattern pattern = Patterns.Single(method => method.Name == name).MakeGenericMethod(typeof(double)).CreateDelegate<Pattern>();
        CandleIndicatorResult whole = pattern(0, s_bars.Length - 1, s_open, s_high, s_low, s_close);
        int[] found = [.. Enumerable.Range(whole.BegIdx, whole.NBElement).Where(bar => whole.Integers[bar - whole.BegIdx] != 0)];
        found.ShouldNotBeEmpty();

        // From the first bar, then around the bars where the pattern is.
        Follow(0, 500);
        foreach (int bar in found.Take(40))
        {
            Follow(Math.Max(bar - whole.BegIdx - 2, 0), Math.Min(bar + 5, s_bars.Length));
        }

        void Follow(int first, int end)
        {
            LiveIndicator<LiveBar, int> live = LiveCandle.Of(pattern);
            for (int bar = first; bar < end; bar++)
            {
                live.Peek(new LiveBar(5, 900, 1, 700));
                int forming = live.Peek(s_bars[bar]);
                live.Update(s_bars[bar]).ShouldBe(bar - first < whole.BegIdx ? 0 : whole.Integers[bar - whole.BegIdx], $"bar {bar}");
                live.Value.ShouldBe(forming);
            }
        }
    }

    [Fact]
    public void Of_TakesAFunctionByItsName()
    {
        LiveCandle.Of(TACandle.CdlHammer).Update(new LiveBar(1, 2, 0.5, 1.5)).ShouldBe(0);
        LiveCandle.Of(TACandle.CdlMatHold).Value.ShouldBe(0);
        LiveCandle.Of((start, end, open, high, low, close) => TACandle.CdlMatHold(start, end, open, high, low, close, 0.4)).Value.ShouldBe(0);
    }

    [Fact]
    public void Of_AFunctionWithoutAValue_Throws()
        => Should.Throw<ArgumentException>(() => LiveCandle.Of((_, _, _, _, _, _) => new CandleIndicatorResult(RetCode.Success, 0, 0, [])));

    // Whole numbers, so that equal prices, and thus the rare patterns, are frequent.
    private static LiveBar[] Market(int count)
    {
        Random random = new(5);
        int close = 100;
        LiveBar[] bars = new LiveBar[count];
        for (int i = 0; i < count; i++)
        {
            int open = random.Next(3) == 0 ? close + random.Next(-6, 7) : close;
            close = Math.Clamp(open + (random.Next(4) == 0 ? random.Next(-9, 10) : random.Next(-2, 3)), 50, 150);
            bars[i] = new LiveBar(open, Math.Max(open, close) + (random.Next(3) * random.Next(4)), Math.Min(open, close) - (random.Next(3) * random.Next(4)), close);
        }

        return bars;
    }
}
