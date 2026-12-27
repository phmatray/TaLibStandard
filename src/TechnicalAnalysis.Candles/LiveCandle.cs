// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Candles;

/// <summary>Candlestick patterns for bars that arrive one at a time.</summary>
public static class LiveCandle
{
    /// <summary>Follows a pattern bar after bar.</summary>
    /// <param name="pattern">
    /// A function of <see cref="TACandle"/>, such as <c>TACandle.CdlHammer</c>. For another penetration than the default, give
    /// a lambda that passes it.
    /// </param>
    /// <returns>The pattern, before its first bar. Its value is that of <see cref="TACandle"/>, and 0 until there are enough bars.</returns>
    /// <remarks>
    /// The function reads the last bars again for each new one, as many as its lookback. The candle settings must not change
    /// afterwards: create the pattern again if they do.
    /// </remarks>
    /// <exception cref="ArgumentException">The function gives no value, even for a long series.</exception>
    public static LiveIndicator<LiveBar, int> Of(
        Func<int, int, double[], double[], double[], double[], CandleIndicatorResult> pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        for (int length = 64; length <= 1 << 17; length *= 2)
        {
            double[] flat = new double[length];
            CandleIndicatorResult result = pattern(0, length - 1, flat, flat, flat, flat);
            if (result.NBElement > 0)
            {
                return new LiveIndicator<PatternState, LiveBar, int>(new PatternState(pattern, result.BegIdx));
            }
        }

        throw new ArgumentException("The pattern gives no value.", nameof(pattern));
    }
}

internal struct PatternState(
    Func<int, int, double[], double[], double[], double[], CandleIndicatorResult> pattern, int lookback) : ILiveState<LiveBar, int>
{
    private Window _open = new(lookback + 1);
    private Window _high = new(lookback + 1);
    private Window _low = new(lookback + 1);
    private Window _close = new(lookback + 1);
    private int _count;

    public static int Nothing => 0;

    public int Next(LiveBar input)
    {
        _open.Add(input.Open);
        _high.Add(input.High);
        _low.Add(input.Low);
        _close.Add(input.Close);
        if (_count < lookback)
        {
            _count++;
            return 0;
        }

        int last = _open.Last;
        return pattern(last, last, _open.Values, _high.Values, _low.Values, _close.Values).Integers[0];
    }
}
