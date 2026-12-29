// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Runtime.CompilerServices;

namespace TechnicalAnalysis.Functions;

/// <summary>
/// Sums of squares and of products of two series around their means, over a window that slides one bar at a time.
/// </summary>
/// <remarks>
/// The running sums hold distances from a point near the window, not prices: squares of raw prices are so
/// much larger than their variance that the difference keeps no significant digit when the spread is small.
/// </remarks>
internal struct RollingMoments(double[] x, double[] y, int period)
{
    private const double Flat = 1e-14;      // TA_EPSILON: below this share of the sums, only rounding is left
    private const double Collapsed = 1e-6;  // a spread this much smaller than it was has lost its digits
    private const int WindowsBetweenRebuilds = 32;

    private int _barsLeft;
    private double _originX;
    private double _originY;
    private double _sumX;
    private double _sumY;
    private double _sumXX;
    private double _sumYY;
    private double _sumXY;
    private double _peakXX;
    private double _peakYY;

    /// <summary>The sum of (x - mean)², 0 when the window is flat.</summary>
    public double SquaresX { get; private set; }

    /// <summary>The sum of (y - mean)², 0 when the window is flat.</summary>
    public double SquaresY { get; private set; }

    /// <summary>The sum of (x - mean of x)(y - mean of y).</summary>
    public double Products { get; private set; }

    /// <summary>Moves the window's last bar to <paramref name="today"/>: any bar at first, then the next one each time.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MoveTo(int today)
    {
        if (--_barsLeft < 0)
        {
            this = Rebuilt(this, today);
            return;
        }

        Add(today, 1);
        _peakXX = Math.Max(_peakXX, _sumXX);
        _peakYY = Math.Max(_peakYY, _sumYY);
        Extract();

        if (SquaresX < Collapsed * _peakXX || SquaresY < Collapsed * _peakYY)
        {
            this = Rebuilt(this, today);
            return;
        }

        // Now rather than on the next bar: the caller may write its output over the input.
        Add(today - period + 1, -1);
    }

    private static double Origin(double[] values, int first, int last)
    {
        double sum = 0;
        bool flat = true;
        for (int i = first; i <= last; i++)
        {
            sum += values[i];
            flat &= values[i] == values[first];
        }

        return flat ? values[first] : sum / (last - first + 1); // the mean of equal values can be off by a rounding
    }

    // On a copy: the caller's window can then stay in registers.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static RollingMoments Rebuilt(RollingMoments window, int today)
    {
        window.Rebuild(today);
        return window;
    }

    private void Rebuild(int today)
    {
        int first = today - period + 1;
        _originX = Origin(x, first, today);
        _originY = Origin(y, first, today);
        _sumX = _sumY = _sumXX = _sumYY = _sumXY = 0;
        for (int i = first; i <= today; i++)
        {
            Add(i, 1);
        }

        _peakXX = _sumXX;
        _peakYY = _sumYY;
        _barsLeft = WindowsBetweenRebuilds * period;
        Extract();
        SquaresX = SquaresX > Flat * _sumXX ? SquaresX : 0;
        SquaresY = SquaresY > Flat * _sumYY ? SquaresY : 0;
        Add(first, -1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Add(int bar, int sign)
    {
        double dx = x[bar] - _originX;
        double dy = y[bar] - _originY;
        _sumX += sign * dx;
        _sumY += sign * dy;
        _sumXX += sign * dx * dx;
        _sumYY += sign * dy * dy;
        _sumXY += sign * dx * dy;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Extract()
    {
        SquaresX = _sumXX - (_sumX * _sumX / period);
        SquaresY = _sumYY - (_sumY * _sumY / period);
        Products = _sumXY - (_sumX * _sumY / period);
    }
}
