// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Functions.TaLib;
using TechnicalAnalysis.Proved;

namespace TechnicalAnalysis.Functions;

/// <summary>The highest or the lowest value of a sliding window, where its bar does not matter.</summary>
internal static class WindowExtremes
{
    public static void Highest(double[] values, int startIdx, int endIdx, int period, double[] output)
        => Fill(values, startIdx, endIdx, period, output, 1.0);

    public static void Lowest(double[] values, int startIdx, int endIdx, int period, double[] output)
        => Fill(values, startIdx, endIdx, period, output, -1.0);

    // van Herk's algorithm: a window covers the end of one block of bars and the start of the next, so two running
    // extremes are enough, whatever the period and without a branch. Same values as the proved Extreme.
    // The output may be the input: only bars that no later window contains are overwritten.
    private static void Fill(double[] values, int startIdx, int endIdx, int period, double[] output, double sign)
    {
        int offset = startIdx - period + 1;
        if (HasNaN(values, offset, endIdx))
        {
            FillWithNaN(values, startIdx, endIdx, period, output, sign);
            return;
        }

        double[] fromBar = new double[period];
        for (int block = offset; block + period - 1 <= endIdx; block += period)
        {
            double extreme = double.NegativeInfinity;
            for (int i = period - 1; i >= 0; i--)
            {
                extreme = TaLibCore.MaxGt(sign * values[block + i], extreme);
                fromBar[i] = extreme;
            }

            output[block - offset] = sign * extreme;
            int next = block + period;
            int count = Math.Min(period - 1, endIdx - next + 1);
            extreme = double.NegativeInfinity;
            for (int i = 0; i < count; i++)
            {
                extreme = TaLibCore.MaxGt(sign * values[next + i], extreme);
                output[block + i + 1 - offset] = sign * TaLibCore.MaxGt(extreme, fromBar[i + 1]);
            }
        }
    }

    private static bool HasNaN(double[] values, int first, int last)
    {
        bool found = false;
        for (int i = first; i <= last; i++)
        {
            found |= double.IsNaN(values[i]);
        }

        return found;
    }

    // What a comparison with NaN gives depends on the order of the comparisons: here, the proved one.
    private static void FillWithNaN(double[] values, int startIdx, int endIdx, int period, double[] output, double sign)
    {
        int bar = -1;
        for (int today = startIdx; today <= endIdx; today++)
        {
            int first = today - period + 1;
            bar = sign > 0 ? Extreme.Highest(values, first, today, bar) : Extreme.Lowest(values, first, today, bar);
            output[today - startIdx] = values[bar];
        }
    }
}
