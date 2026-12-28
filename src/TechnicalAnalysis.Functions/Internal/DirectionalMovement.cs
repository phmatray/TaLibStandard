// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Functions.TaLib;

namespace TechnicalAnalysis.Functions;

/// <summary>Wilder's smoothed directional movement and true range, shared by +DI, -DI, DX and ADX.</summary>
internal struct DirectionalMovement
{
    private double _plus;
    private double _minus;
    private double _range;

    /// <summary>The movement up to a bar, seeded with the sum of the first <paramref name="period"/> - 1 bars.</summary>
    public static DirectionalMovement At(double[] high, double[] low, double[] close, int first, int bar, int period)
    {
        DirectionalMovement movement = default;
        for (int today = first; today <= bar; today++)
        {
            movement.Add(high, low, close, today, today < first + period - 1 ? 1.0 : 1.0 - (1.0 / period));
        }

        return movement;
    }

    /// <summary>
    /// Writes +DM or -DM alone, which need no close. Period 1 gives the movement of each bar. The output may be an input.
    /// </summary>
    public static void Smooth(double[] high, double[] low, int startIdx, int endIdx, int first, int period, double[] output, bool plus)
    {
        double kept = 1.0 - (1.0 / period);
        double total = 0.0;
        for (int today = first; today <= endIdx; today++)
        {
            double up = high[today] - high[today - 1];
            double down = low[today - 1] - low[today];
            (double own, double other) = plus ? (up, down) : (down, up);
            total = (total * (today < first + period - 1 ? 1.0 : kept)) + TaLibCore.KeepIfGt(own, other, TaLibCore.MaxGt(own, 0.0));
            if (today >= startIdx)
            {
                output[today - startIdx] = total;
            }
        }
    }

    /// <summary>Adds the movement of a bar, after keeping only a share of what came before.</summary>
    public void Add(double[] high, double[] low, double[] close, int bar, double kept)
    {
        Add(high[bar] - high[bar - 1], low[bar - 1] - low[bar], TAFunc.TrueRangeAt(high, low, close, bar), kept);
    }

    public void Add(in LiveBar previous, in LiveBar bar, double kept)
    {
        Add(bar.High - previous.High, previous.Low - bar.Low, TAFunc.TrueRangeOf(previous.Close, bar.High, bar.Low), kept);
    }

    private void Add(double up, double down, double range, double kept)
    {

        // Only the larger of the two counts, and only when it is positive. Without a branch, for speed.
        double plus = TaLibCore.MaxGt(up, 0.0);
        double minus = TaLibCore.MaxGt(down, 0.0);
        _plus = (_plus * kept) + TaLibCore.KeepIfGt(up, down, plus);
        _minus = (_minus * kept) + TaLibCore.KeepIfGt(down, up, minus);
        _range = (_range * kept) + range;
    }

    /// <summary>+DI, 0 without a range.</summary>
    public readonly double PlusDI => _range < TAFunc.SmallestNormal ? 0.0 : 100.0 * (_plus / _range);

    /// <summary>-DI, 0 without a range.</summary>
    public readonly double MinusDI => _range < TAFunc.SmallestNormal ? 0.0 : 100.0 * (_minus / _range);

    /// <summary>DX, or the given value where it is not defined: without a range or without a movement.</summary>
    public readonly double Index(double undefined)
    {
        if (_range < TAFunc.SmallestNormal)
        {
            return undefined;
        }

        double minus = 100.0 * (_minus / _range);
        double plus = 100.0 * (_plus / _range);
        double total = minus + plus;
        return TAFunc.IsZero(total) ? undefined : 100.0 * (Math.Abs(minus - plus) / total);
    }
}
