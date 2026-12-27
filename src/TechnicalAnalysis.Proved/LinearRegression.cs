// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Proved;

/// <summary>The least-squares line through a window, whose x is the distance to the window's last bar.</summary>
internal static class LinearRegression
{
    /// <summary>
    /// The two sums the line is made of, for any values: when a sum overflows or holds NaN, so does its definition.
    /// </summary>
    public static void Sums(double[] y, int today, int period, out double sumY, out double sumXY)
        requires 2 <= period && period - 1 <= today && today < y.Length
        ensures Same(sumY, SumY(y, today, period, period))
        ensures Same(sumXY, SumXY(y, today, period, period))
    {
        sumY = 0.0;
        sumXY = 0.0;
        int i = period;
        while (i-- > 0)
            invariant 0 <= i && i <= period
            invariant Same(sumY, SumY(y, today, period, period - i))
            invariant Same(sumXY, SumXY(y, today, period, period - i))
            decreases i
        {
            double value = y[today - i];
            sumY += value;
            sumXY += i * value;
        }
    }

    // The definitions. x runs from period - 1, the oldest bar, down to 0, today: hence the sign of the slope.
    public static pure double SumY(double[] y, int today, int period, int count)
        requires 0 <= count && count <= period && period - 1 <= today && today < y.Length
        reads y
        decreases count
        => count == 0 ? 0.0 : SumY(y, today, period, count - 1) + y[today - (period - count)];

    public static pure double SumXY(double[] y, int today, int period, int count)
        requires 0 <= count && count <= period && period - 1 <= today && today < y.Length
        reads y
        decreases count
        => count == 0
            ? 0.0
            : SumXY(y, today, period, count - 1) + ((period - count) * y[today - (period - count)]);

    // 0 + 1 + ... + (period - 1)
    public static pure long SumX(int period)
        requires 2 <= period && period <= 100000
        ensures 1 <= result && result <= 5000000000
        => (long)period * (period - 1) / 2;

    // period * sum of x² - (sum of x)²
    public static pure double Spread(int period)
        requires 2 <= period && period <= 100000
        ensures result >= 1
        => (double)((long)period * period) * (((long)period * period) - 1) / 12;

    public static pure double Slope(double sumY, double sumXY, int period)
        requires 2 <= period && period <= 100000
        => ((SumX(period) * sumY) - (period * sumXY)) / Spread(period);

    public static pure double Intercept(double sumY, double sumXY, int period)
        requires 2 <= period && period <= 100000
        => (sumY - (Slope(sumY, sumXY, period) * SumX(period))) / period;

    public static pure bool Same(double a, double b)
        => a == b || (!double.IsFinite(a) && !double.IsFinite(b));
}
