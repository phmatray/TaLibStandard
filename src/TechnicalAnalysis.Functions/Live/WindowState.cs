// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

internal struct WindowState<TSeries, TOutput>(Func<Prices, TSeries> indicator, Func<TSeries, int, TOutput> valueAt, int lookback)
    : ILiveState<LiveBar, TOutput>
{
    private readonly int _bars = lookback + 1;
    private Window _open = new(lookback + 1);
    private Window _high = new(lookback + 1);
    private Window _low = new(lookback + 1);
    private Window _close = new(lookback + 1);
    private Window _volume = new(lookback + 1);
    private int _count;

    public static TOutput Nothing { get; } = (TOutput)((object)default(TOutput)! switch
    {
        ValueTuple<double, double> => (double.NaN, double.NaN),
        ValueTuple<double, double, double> => (double.NaN, double.NaN, double.NaN),
        ValueTuple<double, double, double, double> => (double.NaN, double.NaN, double.NaN, double.NaN),
        _ => (object)double.NaN
    });

    public TOutput Next(LiveBar input)
    {
        _open.Add(input.Open);
        _high.Add(input.High);
        _low.Add(input.Low);
        _close.Add(input.Close);
        _volume.Add(input.Volume);
        _count = Math.Min(_count + 1, _bars);

        // ponytail: five new arrays and a whole call for each bar. An indicator that needs better gets its own state.
        return _count < _bars ? Nothing : valueAt(indicator(new Prices(Last(_open), Last(_high), Last(_low), Last(_close), Last(_volume))), lookback);
    }

    private readonly double[] Last(Window window) => window.Newest(_bars).ToArray();
}

/// <summary>Finds how many bars an indicator reads, and that it reads no others.</summary>
internal static class WindowProbe
{
    private const int Longest = 1 << 17;

    public static int Lookback(Func<Prices, double[][]> indicator, string name)
    {
        for (int length = 256; length <= Longest; length *= 2)
        {
            double[][] bars = Bars(length);
            double[][] whole = indicator(Range(bars, 0, length));
            int lookback = whole.Max(output => Array.FindIndex(output, value => !double.IsNaN(value)) is var first and >= 0 ? first : length);

            // Enough bars before the window for a memory of them to show.
            if (lookback < length / 4)
            {
                for (int last = length / 2; last < length; last += length / 64)
                {
                    double[][] window = indicator(Range(bars, last - lookback, lookback + 1));
                    if (whole.Zip(window).Any(pair => Differ(pair.First[last], pair.Second[lookback])))
                    {
                        throw new ArgumentException(
                            "This indicator depends on every bar since the first one, not only on the last bars: Live.Of cannot follow it. " +
                            "Use its own method of Live if it has one, or call it on the whole series.", name);
                    }
                }

                return lookback;
            }
        }

        throw new ArgumentException("The indicator gives no value.", name);
    }

    // The running sums of the whole series drift a little; a real memory shows much more than that.
    private static bool Differ(double whole, double window)
        => double.IsNaN(whole) != double.IsNaN(window) || Math.Abs(whole - window) > 1e-7 * Math.Max(Math.Abs(whole), 1e-3);

    private static Prices Range(double[][] bars, int start, int count)
        => new(
            bars[0].AsSpan(start, count).ToArray(),
            bars[1].AsSpan(start, count).ToArray(),
            bars[2].AsSpan(start, count).ToArray(),
            bars[3].AsSpan(start, count).ToArray(),
            bars[4].AsSpan(start, count).ToArray());

    private static double[][] Bars(int count)
    {
        Random random = new(5);
        double[][] bars = [new double[count], new double[count], new double[count], new double[count], new double[count]];
        double close = 100.0;
        for (int i = 0; i < count; i++)
        {
            // In the second and the last quarter the price stands still, for longer than a window: some averages forget nothing then.
            if (i * 4 / count % 2 == 1)
            {
                bars[0][i] = bars[1][i] = bars[2][i] = bars[3][i] = close;
                bars[4][i] = random.Next(1, 9000);
                continue;
            }

            double open = close * (1.0 + ((random.NextDouble() - 0.5) * 0.01));
            close = Math.Clamp(open * (1.0 + ((random.NextDouble() - 0.5) * 0.04)), 50.0, 200.0);
            bars[0][i] = open;
            bars[1][i] = Math.Max(open, close) * (1.0 + (random.NextDouble() * 0.01));
            bars[2][i] = Math.Min(open, close) * (1.0 - (random.NextDouble() * 0.01));
            bars[3][i] = close;
            bars[4][i] = random.Next(1, 9000);
        }

        return bars;
    }
}
