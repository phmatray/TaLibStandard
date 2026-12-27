// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

public static partial class TAFunc
{
    /// <summary>
    /// Calculates the Pearson Correlation Coefficient - a measure of linear correlation between two variables.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation within the input arrays.</param>
    /// <param name="endIdx">The ending index for the calculation within the input arrays.</param>
    /// <param name="inReal0">Input array of first variable values (e.g., first security's prices).</param>
    /// <param name="inReal1">Input array of second variable values (e.g., second security's prices).</param>
    /// <param name="optInTimePeriod">Number of periods for the correlation calculation. Typical value: 20.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNBElement">The number of valid output elements.</param>
    /// <param name="outReal">Output array for the correlation coefficient values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// Correlation measures the strength and direction of the linear relationship between two variables.
    /// 
    /// Values range from -1 to +1:
    /// - +1: Perfect positive correlation (variables move together)
    /// - 0: No linear correlation
    /// - -1: Perfect negative correlation (variables move inversely)
    /// 
    /// Interpretation:
    /// - 0.8 to 1.0: Very strong positive correlation
    /// - 0.6 to 0.8: Strong positive correlation
    /// - 0.4 to 0.6: Moderate positive correlation
    /// - 0.2 to 0.4: Weak positive correlation
    /// - -0.2 to 0.2: No or negligible correlation
    /// - -0.4 to -0.2: Weak negative correlation
    /// - -0.6 to -0.4: Moderate negative correlation
    /// - -0.8 to -0.6: Strong negative correlation
    /// - -1.0 to -0.8: Very strong negative correlation
    /// 
    /// Uses in trading:
    /// - Pairs trading: Finding highly correlated securities
    /// - Portfolio diversification: Selecting uncorrelated assets
    /// - Risk management: Understanding market relationships
    /// - Intermarket analysis: Studying cross-asset relationships
    /// 
    /// Note: Correlation does not imply causation.
    /// </remarks>
    public static RetCode Correl(
        int startIdx,
        int endIdx,
        in double[] inReal0,
        in double[] inReal1,
        in int optInTimePeriod,
        ref int outBegIdx,
        ref int outNBElement,
        ref double[] outReal)
    {
        double[] inReal0Local = inReal0;
        double[] inReal1Local = inReal1;
        double[] outRealLocal = outReal;
        int optInTimePeriodLocal = optInTimePeriod;
        RetCode validation = ValidationHelper.ValidateAll(
            () => ValidationHelper.ValidateIndexRange(startIdx, endIdx),
            () => ValidationHelper.ValidateArrays(inReal0Local, inReal1Local, outRealLocal),
            () => ValidationHelper.ValidatePeriodRange(optInTimePeriodLocal, 1)
        );
        if (validation != Success)
        {
            return validation;
        }

        startIdx = Math.Max(startIdx, optInTimePeriod - 1);
        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNBElement = 0;
            return Success;
        }

        RollingMoments window = new(inReal0, inReal1, optInTimePeriod);
        for (int today = startIdx; today <= endIdx; today++)
        {
            window.MoveTo(today);
            double squares = window.SquaresX * window.SquaresY;
            outReal[today - startIdx] = squares > 0.0
                ? Math.Clamp(window.Products / Math.Sqrt(squares), -1.0, 1.0)
                : 0.0;
        }

        outBegIdx = startIdx;
        outNBElement = endIdx - startIdx + 1;
        return Success;
    }

    /// <summary>
    /// Returns the lookback period required for Correlation calculation.
    /// </summary>
    /// <param name="optInTimePeriod">Number of periods for the correlation calculation. Valid range: 1 to 100000.</param>
    /// <returns>The number of historical data points required before the first valid correlation value can be calculated, or -1 if parameters are invalid.</returns>
    public static int CorrelLookback(int optInTimePeriod)
    {
        return ValidationHelper.ValidateLookback(optInTimePeriod, adjustment: -1, minPeriod: 1);
    }
}
