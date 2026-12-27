// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>The last values of a series, as many as asked and one more.</summary>
/// <remarks>
/// Each value is written twice, one length apart, so that the last ones always follow each other in memory. A new value
/// takes the place of the oldest, which is one that nobody reads any more: a copy may thus add a value to the shared
/// array without a consequence for the original.
/// </remarks>
internal struct Window(int longest)
{
    private readonly int _size = longest + 1;
    private int _slot = -1;

    /// <summary>The array that holds the values, up to the index <see cref="Last"/>.</summary>
    public double[] Values { get; } = new double[2 * (longest + 1)];

    public readonly int Last => _slot + _size;

    /// <summary>A value, from 0 for the last one to the length asked. It is 0 before the first one.</summary>
    public readonly double this[int barsAgo] => Values[Last - barsAgo];

    public void Add(double value)
    {
        _slot = _slot + 1 == _size ? 0 : _slot + 1;
        Values[_slot] = value;
        Values[_slot + _size] = value;
    }

    public readonly ReadOnlySpan<double> Newest(int count) => Values.AsSpan(Last - count + 1, count);
}
