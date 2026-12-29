// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Proved;

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Aroon Oscillator - a single line indicator that combines Aroon Up and Down.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation within the input arrays.</param>
    /// <param name="endIdx">The ending index for the calculation within the input arrays.</param>
    /// <param name="inHigh">Input array of high prices.</param>
    /// <param name="inLow">Input array of low prices.</param>
    /// <param name="optInTimePeriod">Number of periods for the calculation. Typical value: 25.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNBElement">The number of valid output elements.</param>
    /// <param name="outReal">Output array for the Aroon Oscillator values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// The Aroon Oscillator simplifies the Aroon indicator into a single line.
    /// 
    /// Calculation:
    /// Aroon Oscillator = Aroon Up - Aroon Down
    /// 
    /// Values range from -100 to +100:
    /// - Near +100: Strong uptrend
    /// - Near -100: Strong downtrend
    /// - Near 0: No clear trend or consolidation
    /// 
    /// Trading signals:
    /// - Cross above zero: Bullish signal (uptrend beginning)
    /// - Cross below zero: Bearish signal (downtrend beginning)
    /// - Above +50: Strong bullish momentum
    /// - Below -50: Strong bearish momentum
    /// 
    /// The oscillator format makes it easier to identify trend changes
    /// and gauge trend strength with a single line.
    /// </remarks>
    public static RetCode AroonOsc(
        int startIdx,
        int endIdx,
        in double[] inHigh,
        in double[] inLow,
        in int optInTimePeriod,
        ref int outBegIdx,
        ref int outNBElement,
        ref double[] outReal)
    {
        RetCode validation = ValidationHelper.ValidateAll(
            ValidationHelper.ValidateIndexRange(startIdx, endIdx),
            ValidationHelper.ValidateArrays(inHigh, inLow, outReal),
            ValidationHelper.ValidatePeriodRange(optInTimePeriod)
        );
        if (validation != Success)
        {
            return validation;
        }

        if (startIdx < optInTimePeriod)
        {
            startIdx = optInTimePeriod;
        }

        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNBElement = 0;
            return Success;
        }

        double[] high = inHigh;
        double[] low = inLow;
        double[] output = outReal;
        int period = optInTimePeriod;
        double factor = 100.0 / period;
        int highest = -1;
        int lowest = -1;
        for (int today = startIdx; today <= endIdx; today++)
        {
            highest = Extreme.Highest(high, today - period, today, highest);
            lowest = Extreme.Lowest(low, today - period, today, lowest);
            output[today - startIdx] = factor * (highest - lowest);
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Returns the lookback period required for Aroon Oscillator calculation.
    /// </summary>
    /// <param name="optInTimePeriod">Number of periods for the calculation. Valid range: 2 to 100000.</param>
    /// <returns>The number of historical data points required before the first valid Aroon Oscillator value can be calculated, or -1 if parameters are invalid.</returns>
    public static int AroonOscLookback(int optInTimePeriod)
    {
        return optInTimePeriod is < 2 or > 100000
            ? -1
            : optInTimePeriod;
    }
}
