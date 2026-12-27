// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Functions.TaLib;

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Average True Range (ATR) - a volatility indicator that measures the average range of price movement.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation within the input arrays.</param>
    /// <param name="endIdx">The ending index for the calculation within the input arrays.</param>
    /// <param name="inHigh">Input array of high prices.</param>
    /// <param name="inLow">Input array of low prices.</param>
    /// <param name="inClose">Input array of closing prices.</param>
    /// <param name="optInTimePeriod">Number of periods for the ATR calculation. Typical value: 14.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNBElement">The number of valid output elements.</param>
    /// <param name="outReal">Output array for the ATR values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// ATR measures volatility by calculating the average of the True Range over a specified period.
    /// True Range is the greatest of:
    /// - Current High - Current Low
    /// - |Current High - Previous Close|
    /// - |Current Low - Previous Close|
    /// 
    /// ATR uses:
    /// - Volatility measurement: Higher ATR indicates higher volatility
    /// - Stop-loss placement: Often placed at 2-3 ATR from entry
    /// - Position sizing: Inversely proportional to ATR for risk management
    /// - Breakout confirmation: Moves exceeding 1-2 ATR can signal breakouts
    /// 
    /// ATR is non-directional - it measures volatility regardless of price direction.
    /// </remarks>
    public static RetCode Atr(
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
            ValidationHelper.ValidatePeriodRange(optInTimePeriod, 1)
        );
        if (validation != Success)
        {
            return validation;
        }

        outBegIdx = 0;
        outNBElement = 0;
        int lookbackTotal = AtrLookback(optInTimePeriod);
        if (startIdx < lookbackTotal)
        {
            startIdx = lookbackTotal;
        }

        if (startIdx > endIdx)
        {
            return Success;
        }

        if (optInTimePeriod <= 1)
        {
            return TrueRange(startIdx, endIdx, inHigh, inLow, inClose, ref outBegIdx, ref outNBElement, ref outReal);
        }

        double[] high = inHigh;
        double[] low = inLow;
        double[] close = inClose;
        double[] output = outReal;
        double alpha = 1.0 / optInTimePeriod;
        double beta = 1.0 - alpha;
        double average = AverageRangeAt(high, low, close, startIdx - lookbackTotal + 1, startIdx, optInTimePeriod);
        output[0] = average;
        for (int today = startIdx + 1; today <= endIdx; today++)
        {
            average = Math.FusedMultiplyAdd(beta, average, alpha * TrueRangeAt(high, low, close, today));
            output[today - startIdx] = average;
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    // Wilder's smoothing, average += (range - average) / period, seeded with a simple average from the first bar.
    private static double AverageRangeAt(double[] high, double[] low, double[] close, int first, int bar, int period)
    {
        double alpha = 1.0 / period;
        double sum = 0.0;
        for (int i = 0; i < period; i++)
        {
            sum += TrueRangeAt(high, low, close, first + i);
        }

        double average = sum / period;
        for (int today = first + period; today <= bar; today++)
        {
            average = Math.FusedMultiplyAdd(1.0 - alpha, average, alpha * TrueRangeAt(high, low, close, today));
        }

        return average;
    }

    internal static double TrueRangeAt(double[] high, double[] low, double[] close, int bar)
    {
        return TrueRangeOf(close[bar - 1], high[bar], low[bar]);
    }

    internal static double TrueRangeOf(double previous, double high, double low)
    {
        double range = high - low;
        double up = Math.Abs(previous - high);
        double down = Math.Abs(previous - low);

        // Without a branch: which of the three wins is a coin toss that no processor predicts.
        return TaLibCore.MaxGt(down, TaLibCore.MaxGt(up, range));
    }

    /// <summary>
    /// Returns the lookback period required for ATR calculation.
    /// </summary>
    /// <param name="optInTimePeriod">Number of periods for the ATR calculation. Valid range: 1 to 100000.</param>
    /// <returns>The number of historical data points required before the first valid ATR value can be calculated, or -1 if parameters are invalid.</returns>
    public static int AtrLookback(int optInTimePeriod)
    {
        return ValidationHelper.ValidateLookback(optInTimePeriod, minPeriod: 1, unstablePeriod: FuncUnstId.Atr);
    }
}
