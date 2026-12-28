// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Minus Directional Movement (-DM) - measures downward price movement.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation within the input arrays.</param>
    /// <param name="endIdx">The ending index for the calculation within the input arrays.</param>
    /// <param name="inHigh">Input array of high prices.</param>
    /// <param name="inLow">Input array of low prices.</param>
    /// <param name="optInTimePeriod">Number of periods for the -DM calculation. Valid range: 1 to 100000. Typical value: 14.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNBElement">The number of valid output elements.</param>
    /// <param name="outReal">Output array for the -DM values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// -DM is part of the Directional Movement System developed by Welles Wilder.
    /// It quantifies the magnitude of downward price movements.
    /// 
    /// Calculation:
    /// 1. Raw -DM = Previous Low - Current Low (only if positive and greater than +DM)
    /// 2. If optInTimePeriod = 1: Returns raw -DM values
    /// 3. If optInTimePeriod &gt; 1: Applies Wilder's smoothing:
    ///    - Initial: Sum of first 'period' -DM values
    ///    - Subsequent: Smoothed -DM = Previous Smoothed -DM - (Previous Smoothed -DM / period) + Current -DM
    /// 
    /// Key characteristics:
    /// - -DM is 0 when there's no downward movement or when upward movement is stronger
    /// - Used to calculate -DI (Minus Directional Indicator) when divided by Average True Range
    /// - Part of ADX calculation for trend strength measurement
    /// 
    /// The smoothed -DM values help filter out noise and provide a clearer view of 
    /// the downward directional movement trend.
    /// </remarks>
    public static RetCode MinusDM(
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
            ValidationHelper.ValidatePeriodRange(optInTimePeriod, 1)
        );
        if (validation != Success)
        {
            return validation;
        }

        int lookbackTotal = optInTimePeriod > 1
            ? optInTimePeriod + (int)TACore.Globals.UnstablePeriod[FuncUnstId.MinusDM] - 1
            : 1;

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

        DirectionalMovement.Smooth(inHigh, inLow, startIdx, endIdx, startIdx - lookbackTotal + 1, optInTimePeriod, outReal, plus: false);

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Calculates the lookback period for the Minus Directional Movement (-DM) function.
    /// </summary>
    /// <param name="optInTimePeriod">The time period for the calculation. Valid range: 1 to 100000.</param>
    /// <returns>The number of historical data points required before the first valid -DM value, or -1 if parameters are invalid.</returns>
    /// <remarks>
    /// The lookback period determines how many historical data points are needed before 
    /// the function can produce its first valid output value.
    /// 
    /// For optInTimePeriod = 1: Only 1 data point is needed (raw -DM).
    /// For optInTimePeriod &gt; 1: The lookback includes the smoothing period plus any unstable period.
    /// </remarks>
    public static int MinusDMLookback(int optInTimePeriod)
    {
        return optInTimePeriod switch
        {
            < 1 or > 100000 => -1,
            > 1 => optInTimePeriod + (int)TACore.Globals.UnstablePeriod[FuncUnstId.MinusDM] - 1,
            _ => 1
        };
    }
}
