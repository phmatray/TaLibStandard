// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Common;

/// <summary>
/// The bars of a market, oldest first: the input of every function that is called as <c>prices.Rsi(14)</c>.
/// </summary>
/// <remarks>
/// These functions return one value for each bar: index <c>i</c> of the output is bar <c>i</c>. A bar without a value,
/// such as the first ones, holds <see cref="double.NaN"/>, for which every comparison is false, or 0 in the outputs of
/// type <see cref="int"/>.
/// </remarks>
public sealed class Prices
{
    /// <summary>Bars of which only one price is known. A function that needs another one throws.</summary>
    /// <param name="close">The price of each bar, or any other series.</param>
    public Prices(double[] close)
    {
        ArgumentNullException.ThrowIfNull(close);
        Close = close;
    }

    /// <summary>Bars with their four prices. The arrays are not copied.</summary>
    /// <param name="open">The first price of each bar.</param>
    /// <param name="high">The highest price of each bar.</param>
    /// <param name="low">The lowest price of each bar.</param>
    /// <param name="close">The last price of each bar.</param>
    /// <param name="volume">The volume of each bar, if it is known.</param>
    /// <exception cref="ArgumentException">The arrays do not all have the same length.</exception>
    public Prices(double[] open, double[] high, double[] low, double[] close, double[]? volume = null)
        : this(close)
    {
        Open = SameLength(open, nameof(open));
        High = SameLength(high, nameof(high));
        Low = SameLength(low, nameof(low));
        if (volume is not null)
        {
            Volume = SameLength(volume, nameof(volume));
        }
    }

    /// <summary>Gets the number of bars.</summary>
    public int Count => Close.Length;

    /// <summary>Gets the first price of each bar.</summary>
    /// <exception cref="InvalidOperationException">It is not known.</exception>
    public double[] Open { get => field ?? throw Missing("opening prices"); }

    /// <summary>Gets the highest price of each bar.</summary>
    /// <exception cref="InvalidOperationException">It is not known.</exception>
    public double[] High { get => field ?? throw Missing("high prices"); }

    /// <summary>Gets the lowest price of each bar.</summary>
    /// <exception cref="InvalidOperationException">It is not known.</exception>
    public double[] Low { get => field ?? throw Missing("low prices"); }

    /// <summary>Gets the last price of each bar.</summary>
    public double[] Close { get; }

    /// <summary>Gets the volume of each bar.</summary>
    /// <exception cref="InvalidOperationException">It is not known.</exception>
    public double[] Volume { get => field ?? throw Missing("volumes"); }

    /// <summary>Reads the bars from your own type.</summary>
    /// <typeparam name="T">The type of a bar.</typeparam>
    /// <param name="bars">The bars, oldest first.</param>
    /// <param name="open">Gives the first price of a bar.</param>
    /// <param name="high">Gives the highest price of a bar.</param>
    /// <param name="low">Gives the lowest price of a bar.</param>
    /// <param name="close">Gives the last price of a bar.</param>
    /// <param name="volume">Gives the volume of a bar, if it is known.</param>
    /// <returns>The bars.</returns>
    public static Prices From<T>(
        IEnumerable<T> bars,
        Func<T, decimal> open,
        Func<T, decimal> high,
        Func<T, decimal> low,
        Func<T, decimal> close,
        Func<T, decimal>? volume = null)
    {
        ArgumentNullException.ThrowIfNull(bars);
        T[] all = [.. bars];
        return new Prices(Read(open), Read(high), Read(low), Read(close), volume is null ? null : Read(volume));

        double[] Read(Func<T, decimal> value)
        {
            return Array.ConvertAll(all, bar => (double)value(bar));
        }
    }

    private static InvalidOperationException Missing(string what) => new($"This function needs {what}, which these prices do not have.");

    private double[] SameLength(double[] values, string name)
    {
        ArgumentNullException.ThrowIfNull(values, name);
        return values.Length == Count ? values : throw new ArgumentException($"{values.Length} values for {Count} bars.", name);
    }
}
