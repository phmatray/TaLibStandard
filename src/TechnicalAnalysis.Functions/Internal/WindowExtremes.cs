// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Proved;

namespace TechnicalAnalysis.Functions;

/// <summary>The highest or the lowest value of a sliding window, where its bar does not matter.</summary>
internal static class WindowExtremes
{
    public static void Highest(double[] values, int startIdx, int endIdx, int period, double[] output)
        => Fill(values, startIdx, endIdx, period, output, highest: true);

    public static void Lowest(double[] values, int startIdx, int endIdx, int period, double[] output)
        => Fill(values, startIdx, endIdx, period, output, highest: false);

    // Both ways are proved. What a comparison with NaN gives depends on the order of the comparisons, so a series that
    // holds one takes the way of the functions that return the bar.
    private static void Fill(double[] values, int startIdx, int endIdx, int period, double[] output, bool highest)
    {
        int first = startIdx - period + 1;
        double[] series = ReferenceEquals(values, output) ? [.. values] : values;
        if (!WindowExtreme.HasNoNaN(series, first, endIdx))
        {
            int bar = -1;
            for (int today = startIdx; today <= endIdx; today++, first++)
            {
                bar = highest ? Extreme.Highest(series, first, today, bar) : Extreme.Lowest(series, first, today, bar);
                output[today - startIdx] = series[bar];
            }
        }
        else if (highest)
        {
            WindowExtreme.Highest(series, first, endIdx, period, output);
        }
        else
        {
            WindowExtreme.Lowest(series, first, endIdx, period, output);
        }
    }
}
