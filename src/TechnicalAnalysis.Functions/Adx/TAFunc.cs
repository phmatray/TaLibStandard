// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Average Directional Index (ADX).
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation range.</param>
    /// <param name="endIdx">The ending index for the calculation range.</param>
    /// <param name="inHigh">Array of high prices.</param>
    /// <param name="inLow">Array of low prices.</param>
    /// <param name="inClose">Array of closing prices.</param>
    /// <param name="optInTimePeriod">Number of periods (2 to 100000). Default is 14.</param>
    /// <param name="outBegIdx">The starting index of the output values.</param>
    /// <param name="outNBElement">The number of output values generated.</param>
    /// <param name="outReal">Array to store the calculated ADX values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// The ADX is a trend strength indicator that ranges from 0 to 100.
    /// Values above 25 typically indicate a strong trend, while values below 20 suggest a weak trend.
    /// The indicator does not indicate trend direction, only strength.
    /// </remarks>
    public static RetCode Adx(
        int startIdx,
        int endIdx,
        in double[] inHigh,
        in double[] inLow,
        in double[] inClose,
        in int optInTimePeriod,
        ref int outBegIdx,
        ref int outNBElement,
        ref double[] outReal)
    {
        RetCode validation = ValidationHelper.ValidateAll(
            ValidationHelper.ValidateIndexRange(startIdx, endIdx),
            ValidationHelper.ValidateArrays(inHigh, inLow, inClose, outReal),
            ValidationHelper.ValidatePeriodRange(optInTimePeriod)
        );
        if (validation != Success)
        {
            return validation;
        }

        int lookbackTotal = (optInTimePeriod * 2) + (int)TACore.Globals.UnstablePeriod[FuncUnstId.Adx] - 1;
        if (startIdx < lookbackTotal)
        {
            startIdx = lookbackTotal;
        }

        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNBElement = 0;
            return Success;
        }

        double[] high = inHigh;
        double[] low = inLow;
        double[] close = inClose;
        double[] output = outReal;
        int first = startIdx;
        int last = endIdx;
        double alpha = 1.0 / optInTimePeriod;
        int today = first - lookbackTotal + optInTimePeriod;
        DirectionalMovement movement = DirectionalMovement.At(high, low, close, first - lookbackTotal + 1, today - 1, optInTimePeriod);

        double sum = 0.0;
        for (int i = 0; i < optInTimePeriod; i++)
        {
            movement.Add(high, low, close, today, 1.0 - alpha);
            sum += movement.Index(0.0);
            today++;
        }

        double average = sum / optInTimePeriod;
        for (; today <= first; today++)
        {
            movement.Add(high, low, close, today, 1.0 - alpha);
            average += (movement.Index(average) - average) * alpha;
        }

        output[0] = average;
        for (; today <= last; today++)
        {
            movement.Add(high, low, close, today, 1.0 - alpha);
            average += (movement.Index(average) - average) * alpha;
            output[today - first] = average;
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Calculates the lookback period for the ADX indicator.
    /// </summary>
    /// <param name="optInTimePeriod">Number of periods (2 to 100000).</param>
    /// <returns>The number of historical data points needed before the first ADX value can be calculated, or -1 if the period is invalid.</returns>
    public static int AdxLookback(int optInTimePeriod)
    {
        return optInTimePeriod is < 2 or > 100000
            ? -1
            : (optInTimePeriod * 2) + (int)TACore.Globals.UnstablePeriod[FuncUnstId.Adx] - 1;
    }
}
