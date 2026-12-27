// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using TechnicalAnalysis.Functions.TaLib;

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Ultimate Oscillator - a momentum oscillator that combines short, intermediate, and long-term price movements.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation within the input arrays.</param>
    /// <param name="endIdx">The ending index for the calculation within the input arrays.</param>
    /// <param name="inHigh">Input array of high prices.</param>
    /// <param name="inLow">Input array of low prices.</param>
    /// <param name="inClose">Input array of closing prices.</param>
    /// <param name="optInTimePeriod1">First (shortest) time period. Typical value: 7.</param>
    /// <param name="optInTimePeriod2">Second (intermediate) time period. Typical value: 14.</param>
    /// <param name="optInTimePeriod3">Third (longest) time period. Typical value: 28.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNBElement">The number of valid output elements.</param>
    /// <param name="outReal">Output array for the Ultimate Oscillator values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// The Ultimate Oscillator was developed by Larry Williams to avoid the pitfalls
    /// of single-period oscillators by incorporating multiple timeframes.
    /// 
    /// Calculation:
    /// 1. Calculate Buying Pressure (BP) = Close - True Low
    /// 2. Calculate True Range (TR)
    /// 3. Calculate averages for each period:
    ///    - Average7 = Sum(BP,7) / Sum(TR,7)
    ///    - Average14 = Sum(BP,14) / Sum(TR,14)
    ///    - Average28 = Sum(BP,28) / Sum(TR,28)
    /// 4. UO = 100 * [(4 * Average7) + (2 * Average14) + Average28] / 7
    /// 
    /// Values range from 0 to 100:
    /// - Above 70: Overbought condition
    /// - Below 30: Oversold condition
    /// - 50: Neutral level
    /// 
    /// Trading signals:
    /// - Bullish divergence + break above divergence high
    /// - Bearish divergence + break below divergence low
    /// - Overbought/oversold reversals with confirmation
    /// 
    /// Advantages:
    /// - Reduces false signals by using multiple timeframes
    /// - Less prone to whipsaws than single-period oscillators
    /// - Weighted calculation emphasizes short-term movements
    /// 
    /// Best used in conjunction with price action and trend analysis.
    /// </remarks>
    public static RetCode UltOsc(
        int startIdx,
        int endIdx,
        in double[] inHigh,
        in double[] inLow,
        in double[] inClose,
        int optInTimePeriod1,
        int optInTimePeriod2,
        int optInTimePeriod3,
        ref int outBegIdx,
        ref int outNBElement,
        ref double[] outReal)
    {
        RetCode validation = ValidationHelper.ValidateAll(
            ValidationHelper.ValidateIndexRange(startIdx, endIdx),
            ValidationHelper.ValidateArrays(inHigh, inLow, inClose, outReal),
            ValidationHelper.ValidatePeriodRange(optInTimePeriod1, 1),
            ValidationHelper.ValidatePeriodRange(optInTimePeriod2, 1),
            ValidationHelper.ValidatePeriodRange(optInTimePeriod3, 1)
        );
        if (validation != Success)
        {
            return validation;
        }

        outBegIdx = 0;
        outNBElement = 0;
        startIdx = Math.Max(startIdx, UltOscLookback(optInTimePeriod1, optInTimePeriod2, optInTimePeriod3));
        if (startIdx > endIdx)
        {
            return Success;
        }

        Span<int> periods = [optInTimePeriod1, optInTimePeriod2, optInTimePeriod3];
        periods.Sort();
        int shortPeriod = periods[0];
        int middlePeriod = periods[1];
        int longPeriod = periods[2];

        double[] high = inHigh;
        double[] low = inLow;
        double[] close = inClose;
        double[] output = outReal;
        BuyingPressure shortSum = BuyingPressure.Before(high, low, close, startIdx, shortPeriod);
        BuyingPressure middleSum = BuyingPressure.Before(high, low, close, startIdx, middlePeriod);
        BuyingPressure longSum = BuyingPressure.Before(high, low, close, startIdx, longPeriod);
        for (int today = startIdx; today <= endIdx; today++)
        {
            BuyingPressure added = BuyingPressure.At(high, low, close, today);
            shortSum += added;
            middleSum += added;
            longSum += added;
            double value = (4.0 * shortSum.Share) + (2.0 * middleSum.Share) + longSum.Share;

            // Before the output is written: it may be one of the inputs.
            shortSum -= BuyingPressure.At(high, low, close, today - shortPeriod + 1);
            middleSum -= BuyingPressure.At(high, low, close, today - middlePeriod + 1);
            longSum -= BuyingPressure.At(high, low, close, today - longPeriod + 1);
            output[today - startIdx] = 100.0 * (value / 7.0);
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Returns the lookback period required for Ultimate Oscillator calculation.
    /// </summary>
    /// <param name="optInTimePeriod1">First time period. Valid range: 1 to 100000.</param>
    /// <param name="optInTimePeriod2">Second time period. Valid range: 1 to 100000.</param>
    /// <param name="optInTimePeriod3">Third time period. Valid range: 1 to 100000.</param>
    /// <returns>The number of historical data points required before the first valid Ultimate Oscillator value can be calculated, or -1 if parameters are invalid.</returns>
    public static int UltOscLookback(int optInTimePeriod1, int optInTimePeriod2, int optInTimePeriod3)
    {
        if (optInTimePeriod1 is < 1 or > 100000 ||
            optInTimePeriod2 is < 1 or > 100000 ||
            optInTimePeriod3 is < 1 or > 100000)
        {
            return -1;
        }

        int maxPeriod = (optInTimePeriod1 <= optInTimePeriod2 ? optInTimePeriod2 : optInTimePeriod1) > optInTimePeriod3
            ? optInTimePeriod1 <= optInTimePeriod2 ? optInTimePeriod2 : optInTimePeriod1
            : optInTimePeriod3;
        
        return SmaLookback(maxPeriod) + 1;
    }

    // How far each close rose above the true low, against the true range, over some bars.
    private readonly record struct BuyingPressure(double Pressure, double Range)
    {
        public double Share => SafeDiv(Pressure, Range);

        public static BuyingPressure At(double[] high, double[] low, double[] close, int bar)
            => new(close[bar] + TaLibCore.MaxGt(-low[bar], -close[bar - 1]), TrueRangeAt(high, low, close, bar));

        public static BuyingPressure Before(double[] high, double[] low, double[] close, int bar, int period)
        {
            BuyingPressure sum = default;
            for (int i = bar - period + 1; i < bar; i++)
            {
                sum += At(high, low, close, i);
            }

            return sum;
        }

        public static BuyingPressure operator +(BuyingPressure a, BuyingPressure b) => new(a.Pressure + b.Pressure, a.Range + b.Range);

        public static BuyingPressure operator -(BuyingPressure a, BuyingPressure b) => new(a.Pressure - b.Pressure, a.Range - b.Range);
    }
}
