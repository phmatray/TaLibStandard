// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Money Flow Index (MFI) - a momentum indicator that uses price and volume to identify overbought/oversold conditions.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation within the input arrays.</param>
    /// <param name="endIdx">The ending index for the calculation within the input arrays.</param>
    /// <param name="inHigh">Input array of high prices.</param>
    /// <param name="inLow">Input array of low prices.</param>
    /// <param name="inClose">Input array of closing prices.</param>
    /// <param name="inVolume">Input array of volume data.</param>
    /// <param name="optInTimePeriod">Number of periods for the MFI calculation. Typical value: 14.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNBElement">The number of valid output elements.</param>
    /// <param name="outReal">Output array for the MFI values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// MFI is often called the volume-weighted RSI. It incorporates volume to show money flow in/out of a security.
    /// 
    /// Calculation:
    /// 1. Typical Price = (High + Low + Close) / 3
    /// 2. Money Flow = Typical Price × Volume
    /// 3. Positive Money Flow = Sum of Money Flow on up days
    /// 4. Negative Money Flow = Sum of Money Flow on down days
    /// 5. MFI = 100 - (100 / (1 + Positive Money Flow / Negative Money Flow))
    /// 
    /// Interpretation:
    /// - Range: 0 to 100
    /// - Above 80: Potentially overbought
    /// - Below 20: Potentially oversold
    /// - Divergences with price suggest potential reversals
    /// - Volume confirmation makes MFI more reliable than price-only indicators
    /// </remarks>
    public static RetCode Mfi(
        int startIdx,
        int endIdx,
        in double[] inHigh,
        in double[] inLow,
        in double[] inClose,
        in double[] inVolume,
        in int optInTimePeriod,
        ref int outBegIdx,
        ref int outNBElement,
        ref double[] outReal)
    {
        double[] inCloseLocal = inClose;
        double[] inHighLocal = inHigh;
        double[] inLowLocal = inLow;
        double[] inVolumeLocal = inVolume;
        double[] outRealLocal = outReal;
        int optInTimePeriodLocal = optInTimePeriod;
        RetCode validation = ValidationHelper.ValidateAll(
            () => ValidationHelper.ValidateIndexRange(startIdx, endIdx),
            () => ValidationHelper.ValidateArrays(inHighLocal, inLowLocal, inCloseLocal, inVolumeLocal, outRealLocal),
            () => ValidationHelper.ValidatePeriodRange(optInTimePeriodLocal)
        );
        if (validation != Success)
        {
            return validation;
        }

        int lookbackTotal = MfiLookback(optInTimePeriod);
        startIdx = Math.Max(startIdx, lookbackTotal);
        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNBElement = 0;
            return Success;
        }

        // The money flow of each bar of the window, negative when the typical price fell.
        double[] flows = new double[optInTimePeriod];
        double positive = 0.0;
        double negative = 0.0;
        int stillBars = 0;
        int first = startIdx - lookbackTotal;
        double previous = (inHigh[first] + inLow[first] + inClose[first]) / 3.0;

        for (int today = first + 1; today <= endIdx; today++)
        {
            int slot = today % optInTimePeriod;
            positive -= Math.Max(flows[slot], 0.0);
            negative -= Math.Max(-flows[slot], 0.0);

            double typical = (inHigh[today] + inLow[today] + inClose[today]) / 3.0;
            double move = typical - previous;
            bool moved = Math.Abs(move) > ZeroEpsilon * (Math.Abs(typical) + Math.Abs(previous));
            double flow = moved ? Math.CopySign(typical * inVolume[today], move) : 0.0;
            previous = typical;

            flows[slot] = flow;
            positive += Math.Max(flow, 0.0);
            negative += Math.Max(-flow, 0.0);

            stillBars = flow == 0.0 ? stillBars + 1 : 0;
            if (stillBars >= optInTimePeriod)
            {
                positive = negative = 0.0; // drop what rounding left in the sums
            }

            if (today >= startIdx)
            {
                double total = positive + negative;
                outReal[today - startIdx] = total > 0.0
                    ? 100.0 * (Math.Clamp(positive, 0.0, total) / total)
                    : 0.0; // no money moved: 0 as in TA-Lib 0.8.4 (0.8.5 will answer 50)
            }
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Returns the lookback period required for MFI calculation.
    /// </summary>
    /// <param name="optInTimePeriod">Number of periods for the MFI calculation. Valid range: 2 to 100000.</param>
    /// <returns>The number of historical data points required before the first valid MFI value can be calculated, or -1 if parameters are invalid.</returns>
    public static int MfiLookback(int optInTimePeriod)
    {
        return ValidationHelper.ValidateLookback(optInTimePeriod, unstablePeriod: FuncUnstId.Mfi);
    }
}
