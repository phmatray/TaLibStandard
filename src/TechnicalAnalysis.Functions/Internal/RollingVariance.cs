// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Runtime.CompilerServices;

namespace TechnicalAnalysis.Functions;

/// <summary>
/// The variance of a window that slides one bar at a time: <see cref="RollingMoments"/> for a single series, whose
/// rounding rules it follows, at a third of the cost.
/// </summary>
internal struct RollingVariance(double[] values, int period)
{
    private const double Flat = 1e-14;
    private const double Collapsed = 1e-6;
    private const int WindowsBetweenRebuilds = 32;

    private readonly double _inverse = 1.0 / period;
    private int _barsLeft;
    private double _origin;
    private double _sum;
    private double _squares;
    private double _peak;

    /// <summary>Moves the window's last bar to <paramref name="today"/>: any bar at first, then the next one each time.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double MoveTo(int today)
    {
        if (--_barsLeft < 0)
        {
            (this, double rebuilt) = Rebuilt(this, today);
            return rebuilt;
        }

        double added = values[today] - _origin;
        double sum = _sum + added;
        double squares = _squares + (added * added);
        _peak = squares > _peak ? squares : _peak;

        double mean = sum * _inverse;
        double variance = (squares * _inverse) - (mean * mean);
        if (variance < Collapsed * _peak * _inverse)
        {
            (this, double rebuilt) = Rebuilt(this, today);
            return rebuilt;
        }

        // Now rather than on the next bar: the caller may write its output over the input.
        double removed = values[today - period + 1] - _origin;
        _sum = sum - removed;
        _squares = squares - (removed * removed);
        return variance;
    }

    // On a copy: the caller's window can then stay in registers.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (RollingVariance Window, double Variance) Rebuilt(RollingVariance window, int today)
    {
        double variance = window.Rebuild(today);
        return (window, variance);
    }

    private double Rebuild(int today)
    {
        ReadOnlySpan<double> window = values.AsSpan(today - period + 1, period);
        double total = 0;
        foreach (double value in window)
        {
            total += value;
        }

        // The mean of equal values can be off by a rounding.
        _origin = window.ContainsAnyExcept(window[0]) ? total / period : window[0];
        _sum = 0;
        _squares = 0;
        foreach (double value in window)
        {
            double distance = value - _origin;
            _sum += distance;
            _squares += distance * distance;
        }

        _peak = _squares;
        _barsLeft = WindowsBetweenRebuilds * period;
        double variance = (_squares - (_sum * _sum / period)) / period;
        variance = variance > Flat * _squares / period ? variance : 0;

        double removed = window[0] - _origin;
        _sum -= removed;
        _squares -= removed * removed;
        return variance;
    }
}
