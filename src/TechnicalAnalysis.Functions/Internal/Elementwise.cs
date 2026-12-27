// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Numerics;

namespace TechnicalAnalysis.Functions;

/// <summary>A calculation whose value at a bar depends on the inputs at fixed offsets from that bar only.</summary>
internal interface IElementwise
{
    double At(int bar);

    /// <summary>The values of the <c>Vector&lt;double&gt;.Count</c> bars that start at <paramref name="bar"/>, equal to <see cref="At"/> to the last bit.</summary>
    Vector<double> From(int bar);
}

internal static class Elementwise
{
    // The output may be an input: a bar is written after it is read, and never ahead of it.
    public static void Fill<T>(T calculation, int startIdx, int endIdx, double[] output)
        where T : struct, IElementwise
    {
        int bar = startIdx;
        for (; bar <= endIdx - Vector<double>.Count + 1; bar += Vector<double>.Count)
        {
            calculation.From(bar).CopyTo(output, bar - startIdx);
        }

        for (; bar <= endIdx; bar++)
        {
            output[bar - startIdx] = calculation.At(bar);
        }
    }

    public readonly struct Add(double[] left, double[] right) : IElementwise
    {
        public double At(int bar) => left[bar] + right[bar];

        public Vector<double> From(int bar) => new Vector<double>(left, bar) + new Vector<double>(right, bar);
    }

    public readonly struct Sub(double[] left, double[] right) : IElementwise
    {
        public double At(int bar) => left[bar] - right[bar];

        public Vector<double> From(int bar) => new Vector<double>(left, bar) - new Vector<double>(right, bar);
    }

    public readonly struct Mult(double[] left, double[] right) : IElementwise
    {
        public double At(int bar) => left[bar] * right[bar];

        public Vector<double> From(int bar) => new Vector<double>(left, bar) * new Vector<double>(right, bar);
    }

    public readonly struct Div(double[] left, double[] right) : IElementwise
    {
        public double At(int bar) => left[bar] / right[bar];

        public Vector<double> From(int bar) => new Vector<double>(left, bar) / new Vector<double>(right, bar);
    }

    public readonly struct MedPrice(double[] high, double[] low) : IElementwise
    {
        public double At(int bar) => (high[bar] + low[bar]) / 2.0;

        public Vector<double> From(int bar) => (new Vector<double>(high, bar) + new Vector<double>(low, bar)) / 2.0;
    }

    public readonly struct TypPrice(double[] high, double[] low, double[] close) : IElementwise
    {
        public double At(int bar) => (high[bar] + low[bar] + close[bar]) / 3.0;

        public Vector<double> From(int bar) => (new Vector<double>(high, bar) + new Vector<double>(low, bar) + new Vector<double>(close, bar)) / 3.0;
    }

    public readonly struct WclPrice(double[] high, double[] low, double[] close) : IElementwise
    {
        public double At(int bar) => (high[bar] + low[bar] + (close[bar] * 2.0)) / 4.0;

        public Vector<double> From(int bar) => (new Vector<double>(high, bar) + new Vector<double>(low, bar) + (new Vector<double>(close, bar) * 2.0)) / 4.0;
    }

    public readonly struct AvgPrice(double[] open, double[] high, double[] low, double[] close) : IElementwise
    {
        public double At(int bar) => (high[bar] + low[bar] + close[bar] + open[bar]) / 4.0;

        public Vector<double> From(int bar) => (new Vector<double>(high, bar) + new Vector<double>(low, bar) + new Vector<double>(close, bar) + new Vector<double>(open, bar)) / 4.0;
    }

    public readonly struct Ceil(double[] values) : IElementwise
    {
        public double At(int bar) => Math.Ceiling(values[bar]);

        public Vector<double> From(int bar) => Vector.Ceiling(new Vector<double>(values, bar));
    }

    public readonly struct Floor(double[] values) : IElementwise
    {
        public double At(int bar) => Math.Floor(values[bar]);

        public Vector<double> From(int bar) => Vector.Floor(new Vector<double>(values, bar));
    }

    public readonly struct Sqrt(double[] values) : IElementwise
    {
        public double At(int bar) => Math.Sqrt(values[bar]);

        public Vector<double> From(int bar) => Vector.SquareRoot(new Vector<double>(values, bar));
    }

    public readonly struct Mom(double[] values, int period) : IElementwise
    {
        public double At(int bar) => values[bar] - values[bar - period];

        public Vector<double> From(int bar) => new Vector<double>(values, bar) - new Vector<double>(values, bar - period);
    }
}
