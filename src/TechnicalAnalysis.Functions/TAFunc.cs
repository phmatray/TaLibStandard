// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>
/// Provides technical analysis functions for financial market analysis.
/// </summary>
/// <remarks>
/// This class contains a comprehensive set of technical indicators and mathematical functions
/// commonly used in financial market analysis. All functions are static methods that operate
/// on arrays of price data (open, high, low, close, volume) and return calculated indicator values.
/// 
/// Categories of functions include:
/// - Overlap Studies (Moving Averages, Bollinger Bands, etc.)
/// - Momentum Indicators (RSI, MACD, Stochastic, etc.)
/// - Volume Indicators (OBV, AD, MFI, etc.)
/// - Volatility Indicators (ATR, Standard Deviation, etc.)
/// - Price Transform (Typical Price, Weighted Close, etc.)
/// - Cycle Indicators (Hilbert Transform functions)
/// - Pattern Recognition (Candlestick patterns - in separate classes)
/// - Statistical Functions (Correlation, Beta, etc.)
/// - Mathematical Operations (Trigonometric, Logarithmic, etc.)
/// 
/// All functions follow a consistent pattern:
/// - Input parameters include start/end indices and price arrays
/// - Output parameters include beginning index, number of elements, and result arrays
/// - Return value is a RetCode indicating success or failure
/// - Lookback functions return the number of historical data points required
/// 
/// Thread Safety: All methods are thread-safe as they don't modify shared state.
/// </remarks>
public static partial class TAFunc
{
    // TA_EPSILON / TA_IS_ZERO of TA-Lib C.
    private const double ZeroEpsilon = 1e-14;
    internal static bool IsZero(double v) => Math.Abs(v) < ZeroEpsilon;
    private static double SafeDiv(double num, double den) => IsZero(den) ? 0.0 : num / den;

    // As in TA-Lib: exactly 100 at the edge of the range, and a flat range is judged against its own prices.
    private static double PercentOfRange(double distance, double lowest, double highest)
        => Math.Abs(highest - lowest) <= ZeroEpsilon * (Math.Abs(highest) + Math.Abs(lowest))
            ? 0.0
            : distance / (highest - lowest) * 100.0;

    /// <summary>
    /// Internal implementation of Exponential Moving Average calculation.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation.</param>
    /// <param name="endIdx">The ending index for the calculation.</param>
    /// <param name="inReal0">Input array of values.</param>
    /// <param name="optInTimePeriod0">Number of periods for the EMA.</param>
    /// <param name="optInK1">The smoothing factor (2/(period+1)).</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNbElement">The number of valid output elements.</param>
    /// <param name="outReal0">Output array for the EMA values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// This internal method provides the core EMA calculation used by multiple public functions.
    /// It handles both default and compatibility modes for initialization.
    /// </remarks>
    private static RetCode TA_INT_EMA(int startIdx, int endIdx, double[] inReal0, int optInTimePeriod0, double optInK1, ref int outBegIdx, ref int outNbElement, double[] outReal0)
    {
        startIdx = Math.Max(startIdx, EmaLookbackOf(optInTimePeriod0));
        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNbElement = 0;
            return Success;
        }

        double beta = 1.0 - optInK1;
        double average = EmaAt(inReal0, startIdx, optInTimePeriod0, optInK1);
        outReal0[0] = average;
        for (int today = startIdx + 1; today <= endIdx; today++)
        {
            average = Math.FusedMultiplyAdd(beta, average, optInK1 * inReal0[today]);
            outReal0[today - startIdx] = average;
        }

        outBegIdx = startIdx;
        outNbElement = endIdx - startIdx + 1;
        return Success;
    }

    private static int EmaLookbackOf(int period) => period - 1 + (int)TACore.Globals.UnstablePeriod[FuncUnstId.Ema];

    /// <summary>The exponential average at a bar, seeded as far before it as its lookback goes.</summary>
    private static double EmaAt(double[] values, int bar, int period, double k)
    {
        double beta = 1.0 - k;
        double average;
        int today;
        if (TACore.Globals.Compatibility != Compatibility.Default)
        {
            average = values[0];
            today = 1;
        }
        else
        {
            today = bar - EmaLookbackOf(period);
            double sum = 0.0;
            for (int i = 0; i < period; i++)
            {
                sum += values[today];
                today++;
            }

            average = sum / period;
        }

        for (; today <= bar; today++)
        {
            average = Math.FusedMultiplyAdd(beta, average, k * values[today]);
        }

        return average;
    }
        
    /// <summary>
    /// Internal implementation of MACD (Moving Average Convergence Divergence) calculation.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation.</param>
    /// <param name="endIdx">The ending index for the calculation.</param>
    /// <param name="inReal0">Input array of values (typically closing prices).</param>
    /// <param name="optInFastPeriod0">Fast EMA period (typically 12).</param>
    /// <param name="optInSlowPeriod1">Slow EMA period (typically 26).</param>
    /// <param name="optInSignalPeriod2">Signal line EMA period (typically 9).</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNbElement">The number of valid output elements.</param>
    /// <param name="outMACD0">Output array for MACD line values.</param>
    /// <param name="outMACDSignal1">Output array for signal line values.</param>
    /// <param name="outMACDHist2">Output array for histogram values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// Calculates all three MACD components: MACD line (fast EMA - slow EMA),
    /// signal line (EMA of MACD), and histogram (MACD - signal).
    /// </remarks>
    private static RetCode TA_INT_MACD(int startIdx, int endIdx, double[] inReal0, int optInFastPeriod0, int optInSlowPeriod1, int optInSignalPeriod2, ref int outBegIdx, ref int outNbElement, double[] outMACD0, double[] outMACDSignal1, double[] outMACDHist2)
    {
        if (optInSlowPeriod1 < optInFastPeriod0)
        {
            (optInSlowPeriod1, optInFastPeriod0) = (optInFastPeriod0, optInSlowPeriod1);
        }

        // Without periods: the fixed 12 and 26 of MACDFIX, and their historical factors.
        double slowK = optInSlowPeriod1 != 0 ? 2.0 / (optInSlowPeriod1 + 1) : 0.075;
        double fastK = optInFastPeriod0 != 0 ? 2.0 / (optInFastPeriod0 + 1) : 0.15;
        int slowPeriod = optInSlowPeriod1 != 0 ? optInSlowPeriod1 : 26;
        int fastPeriod = optInFastPeriod0 != 0 ? optInFastPeriod0 : 12;
        int signalLookback = EmaLookbackOf(optInSignalPeriod2);

        startIdx = Math.Max(startIdx, signalLookback + EmaLookbackOf(slowPeriod));
        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNbElement = 0;
            return Success;
        }

        // The three averages advance together, from the bar where the signal is seeded.
        int first = startIdx - signalLookback;
        double slow = EmaAt(inReal0, first, slowPeriod, slowK);
        double fast = EmaAt(inReal0, first, fastPeriod, fastK);
        double slowBeta = 1.0 - slowK;
        double fastBeta = 1.0 - fastK;

        double macd = fast - slow;
        EmaStage signal = new(optInSignalPeriod2);
        signal.Add(macd);
        for (int today = first + 1; today <= startIdx; today++)
        {
            fast = Math.FusedMultiplyAdd(fastBeta, fast, fastK * inReal0[today]);
            slow = Math.FusedMultiplyAdd(slowBeta, slow, slowK * inReal0[today]);
            macd = fast - slow;
            signal.Add(macd);
        }

        outMACD0[0] = macd;
        outMACDSignal1[0] = signal.Value;
        outMACDHist2[0] = macd - signal.Value;
        for (int today = startIdx + 1; today <= endIdx; today++)
        {
            double value = inReal0[today];
            fast = Math.FusedMultiplyAdd(fastBeta, fast, fastK * value);
            slow = Math.FusedMultiplyAdd(slowBeta, slow, slowK * value);
            macd = fast - slow;
            signal.Add(macd);
            int outIdx = today - startIdx;
            outMACD0[outIdx] = macd;
            outMACDSignal1[outIdx] = signal.Value;
            outMACDHist2[outIdx] = macd - signal.Value;
        }

        outBegIdx = startIdx;
        outNbElement = endIdx - startIdx + 1;
        return Success;
    }
        
    /// <summary>
    /// Internal implementation for Price Oscillator calculations (APO and PPO).
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation.</param>
    /// <param name="endIdx">The ending index for the calculation.</param>
    /// <param name="inReal0">Input array of values.</param>
    /// <param name="optInFastPeriod0">Fast moving average period.</param>
    /// <param name="optInSlowPeriod1">Slow moving average period.</param>
    /// <param name="optInMethod2">Moving average type to use.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNbElement">The number of valid output elements.</param>
    /// <param name="outReal0">Output array for oscillator values.</param>
    /// <param name="tempBuffer">Temporary buffer for intermediate calculations.</param>
    /// <param name="doPercentageOutput">0 for absolute values (APO), 1 for percentage values (PPO).</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// This method calculates the difference between two moving averages,
    /// either as an absolute value (APO) or as a percentage (PPO).
    /// </remarks>
    private static RetCode TA_INT_PO(int startIdx, int endIdx, double[] inReal0, int optInFastPeriod0, int optInSlowPeriod1, MAType optInMethod2, ref int outBegIdx, ref int outNbElement, double[] outReal0, double[] tempBuffer, int doPercentageOutput)
    {
        int outBegIdx2 = 0;
        int outNbElement2 = 0;
            
        if (optInSlowPeriod1 < optInFastPeriod0)
        {
            (optInSlowPeriod1, optInFastPeriod0) = (optInFastPeriod0, optInSlowPeriod1);
        }
            
        if (optInMethod2 == MAType.Ema)
        {
            // The fast average starts as early as it can, not with the slow one.
            int fastStart = Math.Max(startIdx, EmaLookbackOf(optInFastPeriod0));
            startIdx = Math.Max(startIdx, EmaLookbackOf(optInSlowPeriod1));
            outBegIdx = startIdx <= endIdx ? startIdx : 0;
            outNbElement = Math.Max(endIdx - startIdx + 1, 0);
            if (startIdx <= endIdx)
            {
                DifferenceOfEmas(fastStart, startIdx, endIdx, inReal0, optInFastPeriod0, optInSlowPeriod1, outReal0, doPercentageOutput != 0);
            }

            return Success;
        }

        RetCode retCode = MovingAverage(startIdx, endIdx, inReal0, optInFastPeriod0, optInMethod2, ref outBegIdx2, ref outNbElement2, ref tempBuffer);
            
        if (retCode == Success)
        {
            int outNbElement1 = 0;
            int outBegIdx1 = 0;
            retCode = MovingAverage(startIdx, endIdx, inReal0, optInSlowPeriod1, optInMethod2, ref outBegIdx1, ref outNbElement1, ref outReal0);
                
            if (retCode == Success)
            {
                int i;
                int j;
                int tempInteger = outBegIdx1 - outBegIdx2;
                    
                if (doPercentageOutput == 0)
                {
                    i = 0;
                    j = tempInteger;
                    while (i < outNbElement1)
                    {
                        outReal0[i] = tempBuffer[j] - outReal0[i];
                        i++;
                        j++;
                    }
                }
                else
                {
                    i = 0;
                    for (j = tempInteger; i < outNbElement1; j++)
                    {
                        double tempReal = outReal0[i];
                        outReal0[i] = (tempBuffer[j] - tempReal) / tempReal * 100.0;
                        i++;
                    }
                }
                outBegIdx = outBegIdx1;
                outNbElement = outNbElement1;
            }
        }
            
        if (retCode != Success)
        {
            outBegIdx = 0;
            outNbElement = 0;
        }
            
        return retCode;
    }

    // The usual case of Apo and Ppo, in one pass.
    private static void DifferenceOfEmas(int fastStart, int startIdx, int endIdx, double[] values, int fastPeriod, int slowPeriod, double[] output, bool percentage)
    {
        double fastK = 2.0 / (fastPeriod + 1);
        double slowK = 2.0 / (slowPeriod + 1);
        double fastBeta = 1.0 - fastK;
        double slowBeta = 1.0 - slowK;
        double slow = EmaAt(values, startIdx, slowPeriod, slowK);
        double fast = EmaAt(values, fastStart, fastPeriod, fastK);
        for (int today = fastStart + 1; today <= startIdx; today++)
        {
            fast = Math.FusedMultiplyAdd(fastBeta, fast, fastK * values[today]);
        }

        output[0] = percentage ? (fast - slow) / slow * 100.0 : fast - slow;
        for (int today = startIdx + 1; today <= endIdx; today++)
        {
            fast = Math.FusedMultiplyAdd(fastBeta, fast, fastK * values[today]);
            slow = Math.FusedMultiplyAdd(slowBeta, slow, slowK * values[today]);
            output[today - startIdx] = percentage ? (fast - slow) / slow * 100.0 : fast - slow;
        }
    }
        
    /// <summary>
    /// Internal implementation of Simple Moving Average calculation.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation.</param>
    /// <param name="endIdx">The ending index for the calculation.</param>
    /// <param name="inReal0">Input array of values.</param>
    /// <param name="optInTimePeriod0">Number of periods for the moving average.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNbElement">The number of valid output elements.</param>
    /// <param name="outReal0">Output array for the SMA values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// Calculates the arithmetic mean of the last n periods using a sliding window approach
    /// for efficient computation.
    /// </remarks>
    private static RetCode TA_INT_SMA(int startIdx, int endIdx, double[] inReal0, int optInTimePeriod0, ref int outBegIdx, ref int outNbElement, double[] outReal0)
    {
        int lookbackTotal = optInTimePeriod0 - 1;
            
        if (startIdx < lookbackTotal)
        {
            startIdx = lookbackTotal;
        }
            
        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNbElement = 0;
            return Success;
        }
            
        double periodTotal = 0.0;
        int trailingIdx = startIdx - lookbackTotal;
        int i = trailingIdx;
            
        if (optInTimePeriod0 > 1)
        {
            while (i < startIdx)
            {
                periodTotal += inReal0[i];
                i++;
            }
        }
            
        int outIdx = 0;
            
        do
        {
            periodTotal += inReal0[i];
            i++;
            double tempReal = periodTotal;
            periodTotal -= inReal0[trailingIdx];
            trailingIdx++;
            outReal0[outIdx] = tempReal / optInTimePeriod0;
            outIdx++;
        }
        while (i <= endIdx);
            
        outNbElement = outIdx;
        outBegIdx = startIdx;
        return Success;
    }
        
    /// <summary>
    /// Internal implementation of Variance calculation.
    /// </summary>
    /// <param name="startIdx">The starting index for the calculation.</param>
    /// <param name="endIdx">The ending index for the calculation.</param>
    /// <param name="inReal0">Input array of values.</param>
    /// <param name="optInTimePeriod0">Number of periods for the variance calculation.</param>
    /// <param name="outBegIdx">The index of the first valid output value.</param>
    /// <param name="outNbElement">The number of valid output elements.</param>
    /// <param name="outReal0">Output array for the variance values.</param>
    /// <returns>A RetCode indicating the success or failure of the calculation.</returns>
    /// <remarks>
    /// Calculates variance using the formula: Var = E[X²] - E[X]², on values measured from the window's
    /// mean: see <see cref="RollingMoments"/>.
    /// </remarks>
    private static RetCode TA_INT_VAR(int startIdx, int endIdx, double[] inReal0, int optInTimePeriod0, ref int outBegIdx, ref int outNbElement, double[] outReal0)
    {
        startIdx = Math.Max(startIdx, optInTimePeriod0 - 1);
        if (startIdx > endIdx)
        {
            outBegIdx = 0;
            outNbElement = 0;
            return Success;
        }

        RollingVariance window = new(inReal0, optInTimePeriod0);
        for (int today = startIdx; today <= endIdx; today++)
        {
            outReal0[today - startIdx] = window.MoveTo(today);
        }

        outNbElement = endIdx - startIdx + 1;
        outBegIdx = startIdx;
        return Success;
    }
}
