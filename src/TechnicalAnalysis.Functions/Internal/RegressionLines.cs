// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Runtime.Intrinsics;
using TechnicalAnalysis.Proved;

namespace TechnicalAnalysis.Functions;

/// <summary>The least-squares lines of a sliding window.</summary>
internal static class RegressionLines
{
    /// <summary>Writes the slope of each line or, when <paramref name="x"/> is given, its value that far from the oldest bar.</summary>
    /// <remarks>
    /// Four windows at a time: each lane makes the additions of the proved <see cref="LinearRegression.Sums"/>, in
    /// the same order, so every result is the same to the last bit. A running sum would be faster on long periods,
    /// but would drift and could not be proved.
    /// </remarks>
    public static void Fill(double[] values, int startIdx, int endIdx, int period, double? x, double[] output)
    {
        double sumX = LinearRegression.SumX(period);
        double spread = LinearRegression.Spread(period);
        int today = startIdx;
        for (; today <= endIdx - 3; today += 4)
        {
            Vector256<double> sumY = Vector256<double>.Zero;
            Vector256<double> sumXY = Vector256<double>.Zero;
            for (int i = period - 1; i >= 0; i--)
            {
                Vector256<double> value = Vector256.Create(values, today - i);
                sumY += value;
                sumXY += value * i;
            }

            Vector256<double> slope = ((sumY * sumX) - (sumXY * period)) / spread;
            Vector256<double> result = x is { } at ? ((sumY - (slope * sumX)) / period) + (slope * at) : slope;
            result.CopyTo(output, today - startIdx);
        }

        for (; today <= endIdx; today++)
        {
            LinearRegression.Sums(values, today, period, out double sumY, out double sumXY);
            double slope = LinearRegression.Slope(sumY, sumXY, period);
            output[today - startIdx] = x is { } at ? LinearRegression.Intercept(sumY, sumXY, period) + (slope * at) : slope;
        }
    }
}
