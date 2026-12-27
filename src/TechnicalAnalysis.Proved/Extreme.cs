// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Runtime.CompilerServices;

namespace TechnicalAnalysis.Proved;

/// <summary>The extreme bar of a window that slides one bar at a time. As everywhere in C#, a comparison with NaN is false.</summary>
internal static class Extreme
{
    /// <summary>The last bar of first..today that no other bar exceeds.</summary>
    /// <param name="values">The series.</param>
    /// <param name="first">The first bar of the window.</param>
    /// <param name="today">The last bar of the window.</param>
    /// <param name="previous">The result for the window that ended the bar before, or -1.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Highest(double[] values, int first, int today, int previous)
        requires 0 <= first && first <= today && today < values.Length
        requires previous < today
        requires previous < first || IsHighest(values, first, today - 1, previous)
        ensures IsHighest(values, first, today, result)
    {
        return previous < first
            ? FindHighest(values, first, today)
            : values[today] >= values[previous] ? today : previous;
    }

    private static int FindHighest(double[] values, int first, int today)
        requires 0 <= first && first <= today && today < values.Length
        ensures IsHighest(values, first, today, result)
    {
        int highest = first;
        double extreme = values[first];
        for (int i = first + 1; i <= today; i++)
            invariant first < i && i <= today + 1
            invariant IsHighest(values, first, i - 1, highest)
            invariant extreme == values[highest] || (double.IsNaN(extreme) && double.IsNaN(values[highest]))
        {
            double value = values[i];
            if (value >= extreme)
            {
                highest = i;
                extreme = value;
            }
        }

        return highest;
    }

    /// <summary>The last bar of first..today that no other bar is below.</summary>
    /// <param name="values">The series.</param>
    /// <param name="first">The first bar of the window.</param>
    /// <param name="today">The last bar of the window.</param>
    /// <param name="previous">The result for the window that ended the bar before, or -1.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Lowest(double[] values, int first, int today, int previous)
        requires 0 <= first && first <= today && today < values.Length
        requires previous < today
        requires previous < first || IsLowest(values, first, today - 1, previous)
        ensures IsLowest(values, first, today, result)
    {
        return previous < first
            ? FindLowest(values, first, today)
            : values[today] <= values[previous] ? today : previous;
    }

    private static int FindLowest(double[] values, int first, int today)
        requires 0 <= first && first <= today && today < values.Length
        ensures IsLowest(values, first, today, result)
    {
        int lowest = first;
        double extreme = values[first];
        for (int i = first + 1; i <= today; i++)
            invariant first < i && i <= today + 1
            invariant IsLowest(values, first, i - 1, lowest)
            invariant extreme == values[lowest] || (double.IsNaN(extreme) && double.IsNaN(values[lowest]))
        {
            double value = values[i];
            if (value <= extreme)
            {
                lowest = i;
                extreme = value;
            }
        }

        return lowest;
    }

    // The bar is in the window, no bar of the window exceeds it, and no later one equals it.
    public static pure bool IsHighest(double[] values, int first, int last, int bar)
        requires 0 <= first && last < values.Length
        reads values
        => first <= bar && bar <= last
            && (forall i in first..last + 1 => !(values[i] > values[bar]))
            && (forall i in bar + 1..last + 1 => !(values[i] >= values[bar]));

    public static pure bool IsLowest(double[] values, int first, int last, int bar)
        requires 0 <= first && last < values.Length
        reads values
        => first <= bar && bar <= last
            && (forall i in first..last + 1 => !(values[i] < values[bar]))
            && (forall i in bar + 1..last + 1 => !(values[i] <= values[bar]));
}
