// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Triple Exponential Moving Average (TEMA) - an indicator with minimal lag.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation within the input array.</param>
    /// <param name="endIdx">The ending index for the calculation within the input array.</param>
    /// <param name="inReal">Input array of price data (typically closing prices).</param>
    /// <param name="optInTimePeriod">Number of periods for the EMA calculation. Typical values: 12, 20.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNBElement">The number of valid output elements.</param>
    /// <param name="outReal">Output array for the TEMA values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// TEMA is calculated as:
    /// TEMA = 3 × EMA - 3 × EMA(EMA) + EMA(EMA(EMA))
    /// 
    /// TEMA reduces lag even more than DEMA by using triple exponential smoothing.
    /// It reacts very quickly to price changes while maintaining smoothness.
    /// 
    /// Benefits:
    /// - Minimal lag compared to traditional moving averages
    /// - Excellent for identifying trend changes early
    /// - Smooth enough to filter out market noise
    /// 
    /// Considerations:
    /// - Can overshoot during volatile periods due to its responsiveness
    /// - Requires more computation than simple moving averages
    /// - Best suited for short to medium-term trend following
    /// </remarks>
    public static RetCode Tema(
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

        outNBElement = 0;
        outBegIdx = 0;
        int lookbackEMA = EmaLookback(optInTimePeriod);
        int lookbackTotal = lookbackEMA * 3;
        if (startIdx < lookbackTotal)
        {
            startIdx = lookbackTotal;
        }

        if (startIdx > endIdx)
        {
            return Success;
        }

        double[] input = inReal;
        double[] output = outReal;
        double k = 2.0 / (optInTimePeriod + 1);
        double beta = 1.0 - k;
        (double once, double second, double third) = TripleEmaAt(input, startIdx, optInTimePeriod, lookbackEMA);
        output[0] = (3.0 * once) - (3.0 * second) + third;
        for (int today = startIdx + 1; today <= endIdx; today++)
        {
            once = Math.FusedMultiplyAdd(beta, once, k * input[today]);
            second = Math.FusedMultiplyAdd(beta, second, k * once);
            third = Math.FusedMultiplyAdd(beta, third, k * second);
            output[today - startIdx] = (3.0 * once) - (3.0 * second) + third;
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Returns the lookback period required for TEMA calculation.
    /// </summary>
    /// <param name="optInTimePeriod">Number of periods for the EMA calculation. Valid range: 2 to 100000.</param>
    /// <returns>The number of historical data points required before the first valid TEMA value can be calculated, or -1 if parameters are invalid.</returns>
    public static int TemaLookback(int optInTimePeriod)
    {
        return optInTimePeriod is < 2 or > 100000 ? -1 : EmaLookback(optInTimePeriod) * 3;
    }

    /// <summary>The average, its average and the average of that one, at a bar.</summary>
    private static (double Once, double Twice, double Thrice) TripleEmaAt(double[] input, int bar, int period, int lookback)
    {
        double k = 2.0 / (period + 1);
        double beta = 1.0 - k;
        int first = bar - (lookback * 2);
        double once = EmaAt(input, first, period, k);
        EmaStage twice = new(period);
        EmaStage thrice = new(period);
        twice.Add(once);
        if (lookback == 0)
        {
            thrice.Add(twice.Value);
        }

        for (int today = first + 1; today <= bar; today++)
        {
            once = Math.FusedMultiplyAdd(beta, once, k * input[today]);
            twice.Add(once);
            if (today >= first + lookback)
            {
                thrice.Add(twice.Value);
            }
        }

        return (once, twice.Value, thrice.Value);
    }
}
