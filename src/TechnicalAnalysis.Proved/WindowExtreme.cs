// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

#pragma warning disable IDE0060 // The parameters of a lemma serve its contract.

namespace TechnicalAnalysis.Proved;

/// <summary>
/// The highest or the lowest value of a sliding window, by van Herk's algorithm: a window covers the end of one block
/// of bars and the start of the next, so two running extremes are enough, whatever the period.
/// </summary>
internal static class WindowExtreme
{
    /// <summary>Writes the highest value of each window of <paramref name="period"/> bars, from the one that starts at <paramref name="first"/>.</summary>
    public static void Highest(double[] values, int first, int last, int period, double[] output)
        requires 1 <= period && 0 <= first && period - 1 <= last - first && last < values.Length
        requires last - first - period + 1 < output.Length && values != output
        requires forall i in first..last + 1 => !double.IsNaN(values[i])
        modifies output
        ensures forall w in 0..last - first - period + 2 => IsHighest(values, first + w, first + w + period - 1, output[w])
    {
        double[] fromBar = new double[period];
        int windows = last - first - period + 2;
        int done = 0;
        while (done < windows)
            invariant 0 <= done && done <= windows
            invariant forall w in 0..done => IsHighest(values, first + w, first + w + period - 1, output[w])
            decreases windows - done
        {
            int block = first + done;
            int end = block + period - 1;
            double extreme = values[end];
            fromBar[period - 1] = extreme;
            assert values[end] == extreme;
            assert IsHighest(values, end, end, extreme);
            for (int i = period - 2; i >= 0; i--)
                invariant -1 <= i && i <= period - 2
                invariant IsHighest(values, block + i + 1, end, extreme)
                invariant forall k in i + 1..period => IsHighest(values, block + k, end, fromBar[k])
                modifies fromBar
                decreases i + 1
            {
                double value = values[block + i];
                double longer = Larger(value, extreme);
                assert IsHighest(values, block + i, block + i, value);
                JoinHighest(values, block + i, block + i, end, value, extreme, longer);
                extreme = longer;
                fromBar[i] = extreme;
            }

            output[done] = extreme;
            int count = Math.Min(period, windows - done);
            if (count > 1)
            {
                extreme = values[end + 1];
                double second = Larger(extreme, fromBar[1]);
                assert IsHighest(values, block + 1, end, fromBar[1]);
                assert values[end + 1] == extreme;
                assert IsHighest(values, end + 1, end + 1, extreme);
                JoinHighest(values, block + 1, end, end + 1, fromBar[1], extreme, second);
                output[done + 1] = second;
                for (int i = 2; i < count; i++)
                    invariant 2 <= i && i <= count
                    invariant IsHighest(values, end + 1, end + i - 1, extreme)
                    invariant forall w in 0..done + i => IsHighest(values, first + w, first + w + period - 1, output[w])
                    modifies output
                {
                    double value = values[end + i];
                    double longer = Larger(value, extreme);
                    assert IsHighest(values, end + i, end + i, value);
                    JoinHighest(values, end + 1, end + i - 1, end + i, extreme, value, longer);
                    extreme = longer;
                    double both = Larger(extreme, fromBar[i]);
                    JoinHighest(values, block + i, end, end + i, fromBar[i], extreme, both);
                    output[done + i] = both;
                }
            }

            done += count;
        }
    }

    /// <summary>The value is in the window, and no other exceeds it.</summary>
    public static pure bool IsHighest(double[] values, int first, int last, double extreme)
        requires 0 <= first && last < values.Length
        reads values
        => (forall i in first..last + 1 => values[i] <= extreme) && (exists i in first..last + 1 => values[i] == extreme);

    private static lemma void JoinHighest(double[] values, int first, int middle, int last, double left, double right, double both)
        requires 0 <= first && first <= middle && middle < last && last < values.Length
        requires IsHighest(values, first, middle, left) && IsHighest(values, middle + 1, last, right)
        requires left <= both && right <= both && (both == left || both == right)
        ensures IsHighest(values, first, last, both)
    {
    }

    /// <summary>Writes the lowest value of each window of <paramref name="period"/> bars, from the one that starts at <paramref name="first"/>.</summary>
    public static void Lowest(double[] values, int first, int last, int period, double[] output)
        requires 1 <= period && 0 <= first && period - 1 <= last - first && last < values.Length
        requires last - first - period + 1 < output.Length && values != output
        requires forall i in first..last + 1 => !double.IsNaN(values[i])
        modifies output
        ensures forall w in 0..last - first - period + 2 => IsLowest(values, first + w, first + w + period - 1, output[w])
    {
        double[] fromBar = new double[period];
        int windows = last - first - period + 2;
        int done = 0;
        while (done < windows)
            invariant 0 <= done && done <= windows
            invariant forall w in 0..done => IsLowest(values, first + w, first + w + period - 1, output[w])
            decreases windows - done
        {
            int block = first + done;
            int end = block + period - 1;
            double extreme = values[end];
            fromBar[period - 1] = extreme;
            assert values[end] == extreme;
            assert IsLowest(values, end, end, extreme);
            for (int i = period - 2; i >= 0; i--)
                invariant -1 <= i && i <= period - 2
                invariant IsLowest(values, block + i + 1, end, extreme)
                invariant forall k in i + 1..period => IsLowest(values, block + k, end, fromBar[k])
                modifies fromBar
                decreases i + 1
            {
                double value = values[block + i];
                double longer = Smaller(value, extreme);
                assert IsLowest(values, block + i, block + i, value);
                JoinLowest(values, block + i, block + i, end, value, extreme, longer);
                extreme = longer;
                fromBar[i] = extreme;
            }

            output[done] = extreme;
            int count = Math.Min(period, windows - done);
            if (count > 1)
            {
                extreme = values[end + 1];
                double second = Smaller(extreme, fromBar[1]);
                assert IsLowest(values, block + 1, end, fromBar[1]);
                assert values[end + 1] == extreme;
                assert IsLowest(values, end + 1, end + 1, extreme);
                JoinLowest(values, block + 1, end, end + 1, fromBar[1], extreme, second);
                output[done + 1] = second;
                for (int i = 2; i < count; i++)
                    invariant 2 <= i && i <= count
                    invariant IsLowest(values, end + 1, end + i - 1, extreme)
                    invariant forall w in 0..done + i => IsLowest(values, first + w, first + w + period - 1, output[w])
                    modifies output
                {
                    double value = values[end + i];
                    double longer = Smaller(value, extreme);
                    assert IsLowest(values, end + i, end + i, value);
                    JoinLowest(values, end + 1, end + i - 1, end + i, extreme, value, longer);
                    extreme = longer;
                    double both = Smaller(extreme, fromBar[i]);
                    JoinLowest(values, block + i, end, end + i, fromBar[i], extreme, both);
                    output[done + i] = both;
                }
            }

            done += count;
        }
    }

    /// <summary>The value is in the window, and no other is below it.</summary>
    public static pure bool IsLowest(double[] values, int first, int last, double extreme)
        requires 0 <= first && last < values.Length
        reads values
        => (forall i in first..last + 1 => values[i] >= extreme) && (exists i in first..last + 1 => values[i] == extreme);

    private static lemma void JoinLowest(double[] values, int first, int middle, int last, double left, double right, double both)
        requires 0 <= first && first <= middle && middle < last && last < values.Length
        requires IsLowest(values, first, middle, left) && IsLowest(values, middle + 1, last, right)
        requires left >= both && right >= both && (both == left || both == right)
        ensures IsLowest(values, first, last, both)
    {
    }

    // Not proved but trusted: each is one instruction of the processor. Math.Max and Math.Min cost several on x64, for NaN
    // and for the sign of zero, which do not matter here.
    [NotVerified]
    private static double Larger(double left, double right)
        requires !double.IsNaN(left) && !double.IsNaN(right)
        ensures left <= result && right <= result && (result == left || result == right)
        => double.MaxNative(left, right);

    [NotVerified]
    private static double Smaller(double left, double right)
        requires !double.IsNaN(left) && !double.IsNaN(right)
        ensures left >= result && right >= result && (result == left || result == right)
        => double.MinNative(left, right);

    /// <summary>True when no value of first..last is NaN, as the two methods above require.</summary>
    public static bool HasNoNaN(double[] values, int first, int last)
        requires 0 <= first && first <= last && last < values.Length
        ensures result == (forall i in first..last + 1 => !double.IsNaN(values[i]))
    {
        bool found = false;
        for (int i = first; i <= last; i++)
            invariant first <= i && i <= last + 1
            invariant found == (exists k in first..i => double.IsNaN(values[k]))
        {
            found |= double.IsNaN(values[i]);
        }

        return !found;
    }
}
