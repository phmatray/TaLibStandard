// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Common;

/// <summary>An indicator that advances one bar at a time. <c>Live</c> and <c>LiveCandle</c> create them.</summary>
/// <typeparam name="TInput">What it reads of a bar: a price, or a <see cref="LiveBar"/>.</typeparam>
/// <typeparam name="TOutput">Its value at a bar.</typeparam>
/// <remarks>An indicator is not made for several threads at once, <see cref="Peek"/> included.</remarks>
public abstract class LiveIndicator<TInput, TOutput>
{
    private protected LiveIndicator(TOutput value)
    {
        Value = value;
    }

    /// <summary>Gets the value at the last bar given to <see cref="Update"/>: <see cref="double.NaN"/> until there are enough bars, or 0 for a pattern.</summary>
    public TOutput Value { get; private protected set; }

    /// <summary>Adds a closed bar.</summary>
    /// <param name="input">The bar that follows the last one.</param>
    /// <returns>The value at this bar: <see cref="double.NaN"/> until there are enough bars, or 0 for a pattern.</returns>
    /// <exception cref="ArgumentException">A number is not finite. The bar does not count, and the indicator is as before.</exception>
    public abstract TOutput Update(TInput input);

    /// <summary>Gives the value at a bar that is still forming, without adding it. Call it again each time the bar changes.</summary>
    /// <param name="input">The bar as it is now.</param>
    /// <returns>What <see cref="Update"/> would return.</returns>
    /// <exception cref="ArgumentException">A number is not finite.</exception>
    public abstract TOutput Peek(TInput input);
}

/// <summary>The memory of an indicator between two bars.</summary>
/// <remarks>
/// A copy that advances by one bar must leave the original as it was: that is how <c>Peek</c> works. A state may share an
/// array with its copy only through <see cref="Window"/>.
/// </remarks>
internal interface ILiveState<TInput, TOutput>
{
    static abstract TOutput Nothing { get; }

    TOutput Next(TInput input);
}

internal sealed class LiveIndicator<TState, TInput, TOutput>(TState state) : LiveIndicator<TInput, TOutput>(TState.Nothing)
    where TState : struct, ILiveState<TInput, TOutput>
{
    // Not readonly, whatever the analyzer says: Next would advance a copy, and the indicator would never move.
#pragma warning disable IDE0044
    private TState _state = state;
#pragma warning restore IDE0044

    public override TOutput Update(TInput input)
    {
        CheckFinite(input);
        return Value = _state.Next(input);
    }

    public override TOutput Peek(TInput input)
    {
        CheckFinite(input);
        TState copy = _state;
        return copy.Next(input);
    }

    // One such number would stay in the sums for ever.
    private static void CheckFinite(TInput input)
    {
        if (input is double price ? !double.IsFinite(price) : input is LiveBar { IsFinite: false })
        {
            throw new ArgumentException($"Not a finite number: {input}.", nameof(input));
        }
    }
}
