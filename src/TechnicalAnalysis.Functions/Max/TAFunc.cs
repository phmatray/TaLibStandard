// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Proved;

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the highest value over a specified period (MAX).
    /// </summary>
    /// <param name="startIdx">The start index for the calculation within the input array.</param>
    /// <param name="endIdx">The end index for the calculation within the input array.</param>
    /// <param name="inReal">The input array of real values.</param>
    /// <param name="optInTimePeriod">The time period over which to find the maximum value. Valid range is 2 to 100000.</param>
    /// <param name="outBegIdx">The beginning index of the output values within the output array.</param>
    /// <param name="outNBElement">The number of elements to be set in the output array.</param>
    /// <param name="outReal">The output array that will contain the maximum values for each period.</param>
    /// <returns>A <see cref="RetCode"/> indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// The MAX function identifies the highest value within a rolling window of the specified period.
    /// This is useful for identifying local peaks and resistance levels in price data.
    /// </remarks>
    public static RetCode Max(
        int startIdx,
        int endIdx,
        in double[] inReal,
        in int optInTimePeriod,
        ref int outBegIdx,
        ref int outNBElement,
        ref double[] outReal)
    {
        RetCode validationResult = ValidationHelper.ValidateSingleInputIndicator(
            startIdx, endIdx, inReal, outReal, optInTimePeriod);
        if (validationResult != Success)
        {
            return validationResult;
        }

        int nbInitialElementNeeded = optInTimePeriod - 1;
        if (startIdx < nbInitialElementNeeded)
        {
            startIdx = nbInitialElementNeeded;
        }

        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNBElement = 0;
            return Success;
        }

        int highest = -1;
        for (int today = startIdx; today <= endIdx; today++)
        {
            highest = Extreme.Highest(inReal, today - optInTimePeriod + 1, today, highest);
            outReal[today - startIdx] = inReal[highest];
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Calculates the lookback period required for the MAX function.
    /// </summary>
    /// <param name="optInTimePeriod">The time period over which to find the maximum value. Valid range is 2 to 100000.</param>
    /// <returns>The number of data points required before the first valid MAX value, or -1 if the period is invalid.</returns>
    public static int MaxLookback(int optInTimePeriod)
        => optInTimePeriod is < 2 or > 100000
            ? -1
            : optInTimePeriod - 1;
}
