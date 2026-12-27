// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Common;

/// <summary>
/// Represents an abstract base class for technical indicators.
/// </summary>
public abstract record IndicatorResult
{
    /// <summary>
    /// Initializes a new instance of the IndicatorBase class.
    /// </summary>
    /// <param name="retCode">The return code indicating the status of the indicator calculation.</param>
    /// <param name="begIdx">The beginning index of the calculated output series.</param>
    /// <param name="nbElement">The number of elements in the calculated output series.</param>
    protected IndicatorResult(RetCode retCode, int begIdx, int nbElement)
    {
        RetCode = retCode;
        BegIdx = begIdx;
        NBElement = nbElement;
    }

    /// <summary>
    /// Gets the return code indicating the status of the indicator calculation.
    /// </summary>
    public RetCode RetCode { get; }

    /// <summary>
    /// Gets the beginning index of the calculated output series.
    /// </summary>
    public int BegIdx { get; }

    /// <summary>
    /// Gets the number of elements in the calculated output series.
    /// </summary>
    public int NBElement { get; }

    /// <summary>
    /// Places an output of this result on the bars of the input: the value of bar <c>i</c> is at index <c>i</c>.
    /// </summary>
    /// <param name="output">An output of this result, such as <c>Real</c>.</param>
    /// <returns>A new array, with <see cref="double.NaN"/> for each bar that has no value.</returns>
    /// <exception cref="ArgumentException">The array is too short to be an output of this result.</exception>
    public double[] Align(double[] output) => Align(output, double.NaN);

    /// <summary>
    /// Places an output of this result on the bars of the input: the value of bar <c>i</c> is at index <c>i</c>.
    /// </summary>
    /// <param name="output">An output of this result, such as <c>Integers</c>.</param>
    /// <returns>A new array, with 0 for each bar that has no value.</returns>
    /// <exception cref="ArgumentException">The array is too short to be an output of this result.</exception>
    public int[] Align(int[] output) => Align(output, 0);

    private T[] Align<T>(T[] output, T missing)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (output.Length < NBElement)
        {
            throw new ArgumentException("The array is not an output of this result.", nameof(output));
        }

        T[] aligned = new T[Math.Max(output.Length, BegIdx + NBElement)];
        Array.Fill(aligned, missing);
        Array.Copy(output, 0, aligned, BegIdx, NBElement);
        return aligned;
    }
}
