// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>
/// The functions of <see cref="TAMath"/> on <see cref="Prices"/>: one value for each bar.
/// </summary>
public static class PriceIndicators
{
    /// <summary>Accelerator/Decelerator Oscillator, for each bar. See <see cref="TAMath"/>.Ac.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">Number of bars in the short moving average of the median price (default 5; range 2..100000).</param>
    /// <param name="slowPeriod">Number of bars in the long moving average of the median price (default 34; range 2..100000).</param>
    /// <param name="signalPeriod">Number of bars in the moving average taken over the oscillator (default 5; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ac(this Prices prices, int fastPeriod = 5, int slowPeriod = 34, int signalPeriod = 5)
    {
        AcResult result = Checked(TAMath.Ac(0, prices.Count - 1, prices.High, prices.Low, fastPeriod, slowPeriod, signalPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Acceleration Bands, for each bar. See <see cref="TAMath"/>.AccBands.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">SMA smoothing period for all three bands (default 20; range 2..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] RealUpperBand, double[] RealMiddleBand, double[] RealLowerBand) AccBands(this Prices prices, int timePeriod = 20)
    {
        AccBandsResult result = Checked(TAMath.AccBands(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return (result.Align(result.RealUpperBand), result.Align(result.RealMiddleBand), result.Align(result.RealLowerBand));
    }

    /// <summary>Accumulation/Distribution Line, for each bar. See <see cref="TAMath"/>.Ad.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ad(this Prices prices)
    {
        AdResult result = Checked(TAMath.Ad(0, prices.Count - 1, prices.High, prices.Low, prices.Close, prices.Volume));
        return result.Align(result.Real);
    }

    /// <summary>Chaikin A/D Oscillator, for each bar. See <see cref="TAMath"/>.AdOsc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">The period for the fast exponential moving average (default: 3).</param>
    /// <param name="slowPeriod">The period for the slow exponential moving average (default: 10).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] AdOsc(this Prices prices, int fastPeriod = 3, int slowPeriod = 10)
    {
        AdOscResult result = Checked(TAMath.AdOsc(0, prices.Count - 1, prices.High, prices.Low, prices.Close, prices.Volume, fastPeriod, slowPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Average Day Range, for each bar. See <see cref="TAMath"/>.Adr.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bar ranges averaged. Published conventions differ and none is authoritative: TradingView's ADR indicator page works its example over 7 bars, TC2000's over 10, and the Qullamaggie screener community reads "ADR" as 20. The value shipped here is ATR's, so the two volatility measures are comparable out of the box (default 14; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Adr(this Prices prices, int timePeriod = 14)
    {
        AdrResult result = Checked(TAMath.Adr(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Average Directional Index, for each bar. See <see cref="TAMath"/>.Adx.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of periods for the ADX calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Adx(this Prices prices, int timePeriod = 14)
    {
        AdxResult result = Checked(TAMath.Adx(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Average Directional Index Rating, for each bar. See <see cref="TAMath"/>.Adxr.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Adxr(this Prices prices, int timePeriod = 14)
    {
        AdxrResult result = Checked(TAMath.Adxr(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Alligator, for each bar. See <see cref="TAMath"/>.Alligator.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="jawPeriod">Number of bars in the jaw's smoothed moving average (default 13; range 1..100000).</param>
    /// <param name="jawShift">Bars ahead of the computing bar at which a chart draws the jaw (default 8; range 0..100000).</param>
    /// <param name="teethPeriod">Number of bars in the teeth's smoothed moving average (default 8; range 1..100000).</param>
    /// <param name="teethShift">Bars ahead of the computing bar at which a chart draws the teeth (default 5; range 0..100000).</param>
    /// <param name="lipsPeriod">Number of bars in the lips' smoothed moving average (default 5; range 1..100000).</param>
    /// <param name="lipsShift">Bars ahead of the computing bar at which a chart draws the lips (default 3; range 0..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] Jaw, double[] Teeth, double[] Lips) Alligator(this Prices prices, int jawPeriod = 13, int jawShift = 8, int teethPeriod = 8, int teethShift = 5, int lipsPeriod = 5, int lipsShift = 3)
    {
        AlligatorResult result = Checked(TAMath.Alligator(0, prices.Count - 1, prices.High, prices.Low, jawPeriod, jawShift, teethPeriod, teethShift, lipsPeriod, lipsShift));
        return (result.Align(result.Jaw), result.Align(result.Teeth), result.Align(result.Lips));
    }

    /// <summary>Arnaud Legoux Moving Average, for each bar. See <see cref="TAMath"/>.Alma.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the window (default 9; range 1..100000).</param>
    /// <param name="sigma">Divides the period to give the Gaussian's width in bars (default 6; minimum 0.01).</param>
    /// <param name="offset">Position of the peak weight, 0 at the oldest bar and 1 at the newest (default 0.85; range 0..1).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Alma(this Prices prices, int timePeriod = 9, double sigma = 6.0, double offset = 0.85)
    {
        AlmaResult result = Checked(TAMath.Alma(0, prices.Count - 1, prices.Close, timePeriod, sigma, offset));
        return result.Align(result.Real);
    }

    /// <summary>Awesome Oscillator, for each bar. See <see cref="TAMath"/>.Ao.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">Number of bars in the short moving average (default 5; range 2..100000).</param>
    /// <param name="slowPeriod">Number of bars in the long moving average (default 34; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ao(this Prices prices, int fastPeriod = 5, int slowPeriod = 34)
    {
        AoResult result = Checked(TAMath.Ao(0, prices.Count - 1, prices.High, prices.Low, fastPeriod, slowPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Absolute Price Oscillator, for each bar. See <see cref="TAMath"/>.Apo.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">The number of periods for the fast moving average (default: 12).</param>
    /// <param name="slowPeriod">The number of periods for the slow moving average (default: 26).</param>
    /// <param name="maType">The type of moving average to use (default: Simple Moving Average).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Apo(this Prices prices, int fastPeriod = 12, int slowPeriod = 26, MAType maType = MAType.Sma)
    {
        ApoResult result = Checked(TAMath.Apo(0, prices.Count - 1, prices.Close, fastPeriod, slowPeriod, maType));
        return result.Align(result.Real);
    }

    /// <summary>Aroon, for each bar. See <see cref="TAMath"/>.Aroon.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The lookback period for the calculation (default: 14).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] AroonDown, double[] AroonUp) Aroon(this Prices prices, int timePeriod = 14)
    {
        AroonResult result = Checked(TAMath.Aroon(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return (result.Align(result.AroonDown), result.Align(result.AroonUp));
    }

    /// <summary>Aroon Oscillator, for each bar. See <see cref="TAMath"/>.AroonOsc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] AroonOsc(this Prices prices, int timePeriod = 14)
    {
        AroonOscResult result = Checked(TAMath.AroonOsc(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Accumulative Swing Index, for each bar. See <see cref="TAMath"/>.Asi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="limitMove">Limit move, the largest one-bar price move the index is scaled against, in price units (default 3; minimum 0.00000001).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Asi(this Prices prices, double limitMove = 3.0)
    {
        AsiResult result = Checked(TAMath.Asi(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, limitMove));
        return result.Align(result.Real);
    }

    /// <summary>Average True Range, for each bar. See <see cref="TAMath"/>.Atr.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to average (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Atr(this Prices prices, int timePeriod = 14)
    {
        AtrResult result = Checked(TAMath.Atr(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Average Deviation, for each bar. See <see cref="TAMath"/>.AvgDev.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Window length (default 14; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] AvgDev(this Prices prices, int timePeriod = 14)
    {
        AvgDevResult result = Checked(TAMath.AvgDev(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Average Price, for each bar. See <see cref="TAMath"/>.AvgPrice.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] AvgPrice(this Prices prices)
    {
        AvgPriceResult result = Checked(TAMath.AvgPrice(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Bollinger BandWidth, for each bar. See <see cref="TAMath"/>.Bbw.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Periods for the MA and standard deviation (default 20; range 2..10000).</param>
    /// <param name="nbDevUp">Standard-deviation multiplier for the upper band (default 2).</param>
    /// <param name="nbDevDn">Standard-deviation multiplier for the lower band (default 2).</param>
    /// <param name="maType">Moving-average type for the middle band (default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Bbw(this Prices prices, int timePeriod = 20, double nbDevUp = 2.0, double nbDevDn = 2.0, MAType maType = MAType.Sma)
    {
        BbwResult result = Checked(TAMath.Bbw(0, prices.Count - 1, prices.Close, timePeriod, nbDevUp, nbDevDn, maType));
        return result.Align(result.Real);
    }

    /// <summary>Beta, for each bar. See <see cref="TAMath"/>.Beta.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="other">The other series, one value for each bar.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Beta(this Prices prices, double[] other, int timePeriod = 5)
    {
        BetaResult result = Checked(TAMath.Beta(0, prices.Count - 1, prices.Close, SameLength(other, prices), timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Bollinger Bands, for each bar. See <see cref="TAMath"/>.BollingerBands.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the moving average calculation (default: 5).</param>
    /// <param name="nbDevUp">The number of standard deviations for the upper band (default: 2.0).</param>
    /// <param name="nbDevDn">The number of standard deviations for the lower band (default: 2.0).</param>
    /// <param name="maType">The type of moving average to use for the middle band (default: SMA).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] RealUpperBand, double[] RealMiddleBand, double[] RealLowerBand) BollingerBands(this Prices prices, int timePeriod = 5, double nbDevUp = 2.0, double nbDevDn = 2.0, MAType maType = MAType.Sma)
    {
        BollingerBandsResult result = Checked(TAMath.BollingerBands(0, prices.Count - 1, prices.Close, timePeriod, nbDevUp, nbDevDn, maType));
        return (result.Align(result.RealUpperBand), result.Align(result.RealMiddleBand), result.Align(result.RealLowerBand));
    }

    /// <summary>Balance of Power, for each bar. See <see cref="TAMath"/>.Bop.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Bop(this Prices prices)
    {
        BopResult result = Checked(TAMath.Bop(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Commodity Channel Index, for each bar. See <see cref="TAMath"/>.Cci.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Cci(this Prices prices, int timePeriod = 14)
    {
        CciResult result = Checked(TAMath.Cci(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Chandelier Exit, for each bar. See <see cref="TAMath"/>.Ce.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Window of the highest high and lowest low, and smoothing period of the Average True Range (default 22; range 2..100000).</param>
    /// <param name="multiplier">Multiplier applied to the Average True Range to offset the lines (default 3; minimum 0).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] RealLong, double[] RealShort) Ce(this Prices prices, int timePeriod = 22, double multiplier = 3.0)
    {
        CeResult result = Checked(TAMath.Ce(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod, multiplier));
        return (result.Align(result.RealLong), result.Align(result.RealShort));
    }

    /// <summary>Center of Gravity, for each bar. See <see cref="TAMath"/>.Cg.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the window (default 10; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Cg(this Prices prices, int timePeriod = 10)
    {
        CgResult result = Checked(TAMath.Cg(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Choppiness Index, for each bar. See <see cref="TAMath"/>.Chop.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the window (default 14; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Chop(this Prices prices, int timePeriod = 14)
    {
        ChopResult result = Checked(TAMath.Chop(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Choppiness Index, True Range Box, for each bar. See <see cref="TAMath"/>.ChopTr.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the window (default 14; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] ChopTr(this Prices prices, int timePeriod = 14)
    {
        ChopTrResult result = Checked(TAMath.ChopTr(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Chande Kroll Stop, for each bar. See <see cref="TAMath"/>.Cksp.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Window of the highest high and lowest low, and smoothing period of the Average True Range (default 10; range 2..100000).</param>
    /// <param name="multiplier">Multiplier applied to the Average True Range to offset the first stops (default 1; minimum 0).</param>
    /// <param name="stopPeriod">Window over which each first stop takes its extreme (default 9; range 1..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] HighStop, double[] LowStop) Cksp(this Prices prices, int timePeriod = 10, double multiplier = 1.0, int stopPeriod = 9)
    {
        CkspResult result = Checked(TAMath.Cksp(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod, multiplier, stopPeriod));
        return (result.Align(result.HighStop), result.Align(result.LowStop));
    }

    /// <summary>Chaikin Money Flow, for each bar. See <see cref="TAMath"/>.Cmf.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the window (default 20; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Cmf(this Prices prices, int timePeriod = 20)
    {
        CmfResult result = Checked(TAMath.Cmf(0, prices.Count - 1, prices.High, prices.Low, prices.Close, prices.Volume, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Chande Momentum Oscillator, for each bar. See <see cref="TAMath"/>.Cmo.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Cmo(this Prices prices, int timePeriod = 14)
    {
        CmoResult result = Checked(TAMath.Cmo(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Chande Momentum Oscillator, Unsmoothed, for each bar. See <see cref="TAMath"/>.Cmou.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of trailing price changes summed (default 14; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Cmou(this Prices prices, int timePeriod = 14)
    {
        CmouResult result = Checked(TAMath.Cmou(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Coppock Curve, for each bar. See <see cref="TAMath"/>.Coppock.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="wmaPeriod">Smoothing period for the ROC sum (default 10; range 1..100000).</param>
    /// <param name="roc1Period">Short rate-of-change period (default 11; range 1..100000).</param>
    /// <param name="roc2Period">Long rate-of-change period (default 14; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Coppock(this Prices prices, int wmaPeriod = 10, int roc1Period = 11, int roc2Period = 14)
    {
        CoppockResult result = Checked(TAMath.Coppock(0, prices.Count - 1, prices.Close, wmaPeriod, roc1Period, roc2Period));
        return result.Align(result.Real);
    }

    /// <summary>Pearson Correlation, for each bar. See <see cref="TAMath"/>.Correl.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="other">The other series, one value for each bar.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Correl(this Prices prices, double[] other, int timePeriod = 30)
    {
        CorrelResult result = Checked(TAMath.Correl(0, prices.Count - 1, prices.Close, SameLength(other, prices), timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Central Pivot Range, for each bar. See <see cref="TAMath"/>.Cpr.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] RealUpperBand, double[] RealMiddleBand, double[] RealLowerBand) Cpr(this Prices prices)
    {
        CprResult result = Checked(TAMath.Cpr(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return (result.Align(result.RealUpperBand), result.Align(result.RealMiddleBand), result.Align(result.RealLowerBand));
    }

    /// <summary>Connors RSI, for each bar. See <see cref="TAMath"/>.Crsi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Period of the RSI of the closes (default 3; range 2..100000).</param>
    /// <param name="streakPeriod">Period of the RSI of the up/down streak (default 2; range 2..100000).</param>
    /// <param name="rankPeriod">Number of earlier one-bar returns each return is ranked against (default 100; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Crsi(this Prices prices, int timePeriod = 3, int streakPeriod = 2, int rankPeriod = 100)
    {
        CrsiResult result = Checked(TAMath.Crsi(0, prices.Count - 1, prices.Close, timePeriod, streakPeriod, rankPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Correlation Trend Indicator, for each bar. See <see cref="TAMath"/>.Cti.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of trailing values correlated against the ramp (default 20; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Cti(this Prices prices, int timePeriod = 20)
    {
        CtiResult result = Checked(TAMath.Cti(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Cumulative Sum, for each bar. See <see cref="TAMath"/>.CumSum.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] CumSum(this Prices prices)
    {
        CumSumResult result = Checked(TAMath.CumSum(0, prices.Count - 1, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Chaikin's Volatility, for each bar. See <see cref="TAMath"/>.Cvi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the exponential average of the high-low spread (default 10; range 2..100000).</param>
    /// <param name="rocPeriod">How many bars back the percent change reaches (default 10; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Cvi(this Prices prices, int timePeriod = 10, int rocPeriod = 10)
    {
        CviResult result = Checked(TAMath.Cvi(0, prices.Count - 1, prices.High, prices.Low, timePeriod, rocPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Double Exponential Moving Average, for each bar. See <see cref="TAMath"/>.Dema.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the DEMA calculation. Default is 30.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Dema(this Prices prices, int timePeriod = 30)
    {
        DemaResult result = Checked(TAMath.Dema(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Donchian Channels, for each bar. See <see cref="TAMath"/>.Donchian.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the extrema window (default 20; range 2..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] RealUpperBand, double[] RealMiddleBand, double[] RealLowerBand) Donchian(this Prices prices, int timePeriod = 20)
    {
        DonchianResult result = Checked(TAMath.Donchian(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return (result.Align(result.RealUpperBand), result.Align(result.RealMiddleBand), result.Align(result.RealLowerBand));
    }

    /// <summary>Derivative Oscillator, for each bar. See <see cref="TAMath"/>.Dosc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Period of the RSI (default 14; range 2..100000).</param>
    /// <param name="firstPeriod">Period of the first smoothing, applied to the RSI (default 5; range 2..100000).</param>
    /// <param name="secondPeriod">Period of the second smoothing, applied to the first (default 3; range 2..100000).</param>
    /// <param name="signalPeriod">Period of the simple average subtracted from the smoothed line (default 9; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Dosc(this Prices prices, int timePeriod = 14, int firstPeriod = 5, int secondPeriod = 3, int signalPeriod = 9)
    {
        DoscResult result = Checked(TAMath.Dosc(0, prices.Count - 1, prices.Close, timePeriod, firstPeriod, secondPeriod, signalPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Detrended Price Oscillator, for each bar. See <see cref="TAMath"/>.Dpo.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars spanned by the moving average being removed; the displacement is derived from it (default 20; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Dpo(this Prices prices, int timePeriod = 20)
    {
        DpoResult result = Checked(TAMath.Dpo(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Directional Movement Index, for each bar. See <see cref="TAMath"/>.Dx.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Dx(this Prices prices)
    {
        DxResult result = Checked(TAMath.Dx(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Directional Movement Index, for each bar. See <see cref="TAMath"/>.Dx.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Dx(this Prices prices, int timePeriod)
    {
        DxResult result = Checked(TAMath.Dx(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Elder's Force Index, for each bar. See <see cref="TAMath"/>.Efi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">EMA period applied to the force series (default 13; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Efi(this Prices prices, int timePeriod = 13)
    {
        EfiResult result = Checked(TAMath.Efi(0, prices.Count - 1, prices.Close, prices.Volume, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Exponential Moving Average, for each bar. See <see cref="TAMath"/>.Ema.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the EMA calculation. Default is 30.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ema(this Prices prices, int timePeriod = 30)
    {
        EmaResult result = Checked(TAMath.Ema(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Ease of Movement, for each bar. See <see cref="TAMath"/>.Emv.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of one-bar values in the simple moving average (default 14; range 1..100000).</param>
    /// <param name="volumeDivisor">Volume is divided by this before it forms the box ratio (default 10000; minimum 1).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Emv(this Prices prices, int timePeriod = 14, double volumeDivisor = 10000.0)
    {
        EmvResult result = Checked(TAMath.Emv(0, prices.Count - 1, prices.High, prices.Low, prices.Volume, timePeriod, volumeDivisor));
        return result.Align(result.Real);
    }

    /// <summary>Kaufman Efficiency Ratio, for each bar. See <see cref="TAMath"/>.Er.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of one-bar changes in the path sum (<c>KAMA</c>'s <c>timePeriod</c> is the same window, under its own default) (default 10; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Er(this Prices prices, int timePeriod = 10)
    {
        ErResult result = Checked(TAMath.Er(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Elder Ray Index, for each bar. See <see cref="TAMath"/>.Eri.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the EMA of close (default 13; range 1..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] BullPower, double[] BearPower) Eri(this Prices prices, int timePeriod = 13)
    {
        EriResult result = Checked(TAMath.Eri(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return (result.Align(result.BullPower), result.Align(result.BearPower));
    }

    /// <summary>Fisher Transform, for each bar. See <see cref="TAMath"/>.Fisher.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the channel the midpoint is located in (default 10; range 2..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] FisherValue, double[] Trigger) Fisher(this Prices prices, int timePeriod = 10)
    {
        FisherResult result = Checked(TAMath.Fisher(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return (result.Align(result.FisherValue), result.Align(result.Trigger));
    }

    /// <summary>Forecast Oscillator, for each bar. See <see cref="TAMath"/>.Fosc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the regression window (default 5; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Fosc(this Prices prices, int timePeriod = 5)
    {
        FoscResult result = Checked(TAMath.Fosc(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Williams Fractal, for each bar. See <see cref="TAMath"/>.Fractal.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="leftBars">Bars before the pivot that it must strictly dominate (default 2; range 1..100000).</param>
    /// <param name="rightBars">Bars after the pivot that it must strictly dominate, and the delay before the verdict is reported (default 2; range 1..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (int[] SwingHigh, int[] SwingLow) Fractal(this Prices prices, int leftBars = 2, int rightBars = 2)
    {
        FractalResult result = Checked(TAMath.Fractal(0, prices.Count - 1, prices.High, prices.Low, leftBars, rightBars));
        return (result.Align(result.SwingHigh), result.Align(result.SwingLow));
    }

    /// <summary>Fractal Adaptive Moving Average, for each bar. See <see cref="TAMath"/>.Frama.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the window, split into two equal halves (default 16; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Frama(this Prices prices, int timePeriod = 16)
    {
        FramaResult result = Checked(TAMath.Frama(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Gator Oscillator, for each bar. See <see cref="TAMath"/>.Gator.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="jawPeriod">Number of bars in the jaw's smoothed moving average (default 13; range 1..100000).</param>
    /// <param name="jawShift">Bars ahead of the computing bar at which a chart draws the jaw (default 8; range 0..100000).</param>
    /// <param name="teethPeriod">Number of bars in the teeth's smoothed moving average (default 8; range 1..100000).</param>
    /// <param name="teethShift">Bars ahead of the computing bar at which a chart draws the teeth (default 5; range 0..100000).</param>
    /// <param name="lipsPeriod">Number of bars in the lips' smoothed moving average (default 5; range 1..100000).</param>
    /// <param name="lipsShift">Bars ahead of the computing bar at which a chart draws the lips (default 3; range 0..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] Upper, double[] Lower) Gator(this Prices prices, int jawPeriod = 13, int jawShift = 8, int teethPeriod = 8, int teethShift = 5, int lipsPeriod = 5, int lipsShift = 3)
    {
        GatorResult result = Checked(TAMath.Gator(0, prices.Count - 1, prices.High, prices.Low, jawPeriod, jawShift, teethPeriod, teethShift, lipsPeriod, lipsShift));
        return (result.Align(result.Upper), result.Align(result.Lower));
    }

    /// <summary>Heikin-Ashi Candles, for each bar. See <see cref="TAMath"/>.Ha.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] HAOpen, double[] HAHigh, double[] HALow, double[] HAClose) Ha(this Prices prices)
    {
        HaResult result = Checked(TAMath.Ha(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return (result.Align(result.HAOpen), result.Align(result.HAHigh), result.Align(result.HALow), result.Align(result.HAClose));
    }

    /// <summary>Hull Moving Average, for each bar. See <see cref="TAMath"/>.Hma.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the full-period WMA; the half and square-root periods derive from it (default 20; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Hma(this Prices prices, int timePeriod = 20)
    {
        HmaResult result = Checked(TAMath.Hma(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Dominant Cycle Period, for each bar. See <see cref="TAMath"/>.HtDcPeriod.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] HtDcPeriod(this Prices prices)
    {
        HtDcPeriodResult result = Checked(TAMath.HtDcPeriod(0, prices.Count - 1, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Dominant Cycle Phase, for each bar. See <see cref="TAMath"/>.HtDcPhase.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] HtDcPhase(this Prices prices)
    {
        HtDcPhaseResult result = Checked(TAMath.HtDcPhase(0, prices.Count - 1, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Phasor Components, for each bar. See <see cref="TAMath"/>.HtPhasor.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] InPhase, double[] Quadrature) HtPhasor(this Prices prices)
    {
        HtPhasorResult result = Checked(TAMath.HtPhasor(0, prices.Count - 1, prices.Close));
        return (result.Align(result.InPhase), result.Align(result.Quadrature));
    }

    /// <summary>Hilbert Transform SineWave, for each bar. See <see cref="TAMath"/>.HtSine.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] Sine, double[] LeadSine) HtSine(this Prices prices)
    {
        HtSineResult result = Checked(TAMath.HtSine(0, prices.Count - 1, prices.Close));
        return (result.Align(result.Sine), result.Align(result.LeadSine));
    }

    /// <summary>Trend vs Cycle Mode, for each bar. See <see cref="TAMath"/>.HtTrendMode.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] HtTrendMode(this Prices prices)
    {
        HtTrendModeResult result = Checked(TAMath.HtTrendMode(0, prices.Count - 1, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Hilbert Transform Instantaneous Trendline, for each bar. See <see cref="TAMath"/>.HtTrendline.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] HtTrendline(this Prices prices)
    {
        HtTrendlineResult result = Checked(TAMath.HtTrendline(0, prices.Count - 1, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Internal Bar Strength, for each bar. See <see cref="TAMath"/>.Ibs.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ibs(this Prices prices)
    {
        IbsResult result = Checked(TAMath.Ibs(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Ichimoku Kinko Hyo, for each bar. See <see cref="TAMath"/>.Ichimoku.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="tenkanPeriod">Period of the conversion line (default 9; range 2..100000).</param>
    /// <param name="kijunPeriod">Period of the base line, and the forward shift of the two spans (default 26; range 2..100000).</param>
    /// <param name="senkouBPeriod">Period of the second leading span (default 52; range 2..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] TenkanSen, double[] KijunSen, double[] SenkouSpanA, double[] SenkouSpanB) Ichimoku(this Prices prices, int tenkanPeriod = 9, int kijunPeriod = 26, int senkouBPeriod = 52)
    {
        IchimokuResult result = Checked(TAMath.Ichimoku(0, prices.Count - 1, prices.High, prices.Low, tenkanPeriod, kijunPeriod, senkouBPeriod));
        return (result.Align(result.TenkanSen), result.Align(result.KijunSen), result.Align(result.SenkouSpanA), result.Align(result.SenkouSpanB));
    }

    /// <summary>Intraday Momentum Index, for each bar. See <see cref="TAMath"/>.Imi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Rolling window length for the up/down body sums (default 14; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Imi(this Prices prices, int timePeriod = 14)
    {
        ImiResult result = Checked(TAMath.Imi(0, prices.Count - 1, prices.Open, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Kaufman Adaptive Moving Average, for each bar. See <see cref="TAMath"/>.Kama.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the KAMA calculation. Default is 30.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Kama(this Prices prices, int timePeriod = 30)
    {
        KamaResult result = Checked(TAMath.Kama(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Keltner Channels, for each bar. See <see cref="TAMath"/>.Kc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Smoothing period of the typical price moving average (default 20; range 2..100000).</param>
    /// <param name="atrPeriod">Smoothing period of the Average True Range (default 10; range 1..100000).</param>
    /// <param name="nbDev">Multiplier applied to the Average True Range (default 2).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] RealUpperBand, double[] RealMiddleBand, double[] RealLowerBand) Kc(this Prices prices, int timePeriod = 20, int atrPeriod = 10, double nbDev = 2.0)
    {
        KcResult result = Checked(TAMath.Kc(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod, atrPeriod, nbDev));
        return (result.Align(result.RealUpperBand), result.Align(result.RealMiddleBand), result.Align(result.RealLowerBand));
    }

    /// <summary>KDJ Stochastic, for each bar. See <see cref="TAMath"/>.Kdj.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastKPeriod">Lookback window for the raw stochastic high-low range (default 9; range 1..100000).</param>
    /// <param name="slowKPeriod">Smoothing period turning the raw stochastic into K (default 3; range 1..10000).</param>
    /// <param name="slowKMAType">MA type used to smooth into K (default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <param name="slowDPeriod">Smoothing period for the D signal line (default 3; range 1..10000).</param>
    /// <param name="slowDMAType">MA type used for the D line (default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] K, double[] D, double[] J) Kdj(this Prices prices, int fastKPeriod = 9, int slowKPeriod = 3, MAType slowKMAType = MAType.Rma, int slowDPeriod = 3, MAType slowDMAType = MAType.Rma)
    {
        KdjResult result = Checked(TAMath.Kdj(0, prices.Count - 1, prices.High, prices.Low, prices.Close, fastKPeriod, slowKPeriod, slowKMAType, slowDPeriod, slowDMAType));
        return (result.Align(result.K), result.Align(result.D), result.Align(result.J));
    }

    /// <summary>Know Sure Thing, for each bar. See <see cref="TAMath"/>.Kst.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="roc1Period">Rate-of-change period of leg 1 (weight 1) (default 10; range 1..100000).</param>
    /// <param name="roc2Period">Rate-of-change period of leg 2 (weight 2) (default 15; range 1..100000).</param>
    /// <param name="roc3Period">Rate-of-change period of leg 3 (weight 3) (default 20; range 1..100000).</param>
    /// <param name="roc4Period">Rate-of-change period of leg 4 (weight 4) (default 30; range 1..100000).</param>
    /// <param name="sma1Period">Simple-moving-average period smoothing leg 1 (default 10; range 1..100000).</param>
    /// <param name="sma2Period">Simple-moving-average period smoothing leg 2 (default 10; range 1..100000).</param>
    /// <param name="sma3Period">Simple-moving-average period smoothing leg 3 (default 10; range 1..100000).</param>
    /// <param name="sma4Period">Simple-moving-average period smoothing leg 4 (default 15; range 1..100000).</param>
    /// <param name="signalPeriod">Simple-moving-average period of the signal line (default 9; range 1..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] KST, double[] KSTSignal) Kst(this Prices prices, int roc1Period = 10, int roc2Period = 15, int roc3Period = 20, int roc4Period = 30, int sma1Period = 10, int sma2Period = 10, int sma3Period = 10, int sma4Period = 15, int signalPeriod = 9)
    {
        KstResult result = Checked(TAMath.Kst(0, prices.Count - 1, prices.Close, roc1Period, roc2Period, roc3Period, roc4Period, sma1Period, sma2Period, sma3Period, sma4Period, signalPeriod));
        return (result.Align(result.KST), result.Align(result.KSTSignal));
    }

    /// <summary>Know Sure Thing with Controllable Averages, for each bar. See <see cref="TAMath"/>.KstExt.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="roc1Period">Rate-of-change period of leg 1 (weight 1) (default 10; range 1..100000).</param>
    /// <param name="roc2Period">Rate-of-change period of leg 2 (weight 2) (default 15; range 1..100000).</param>
    /// <param name="roc3Period">Rate-of-change period of leg 3 (weight 3) (default 20; range 1..100000).</param>
    /// <param name="roc4Period">Rate-of-change period of leg 4 (weight 4) (default 30; range 1..100000).</param>
    /// <param name="ma1Period">Period of the MA smoothing leg 1 (default 10; range 1..10000).</param>
    /// <param name="ma2Period">Period of the MA smoothing leg 2 (default 10; range 1..10000).</param>
    /// <param name="ma3Period">Period of the MA smoothing leg 3 (default 10; range 1..10000).</param>
    /// <param name="ma4Period">Period of the MA smoothing leg 4 (default 15; range 1..10000).</param>
    /// <param name="signalPeriod">Period of the signal-line MA (default 9; range 1..10000).</param>
    /// <param name="rocMAType">MA type smoothing the four legs (default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <param name="signalMAType">MA type for the signal line (default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] KST, double[] KSTSignal) KstExt(this Prices prices, int roc1Period = 10, int roc2Period = 15, int roc3Period = 20, int roc4Period = 30, int ma1Period = 10, int ma2Period = 10, int ma3Period = 10, int ma4Period = 15, int signalPeriod = 9, MAType rocMAType = MAType.Sma, MAType signalMAType = MAType.Sma)
    {
        KstExtResult result = Checked(TAMath.KstExt(0, prices.Count - 1, prices.Close, roc1Period, roc2Period, roc3Period, roc4Period, ma1Period, ma2Period, ma3Period, ma4Period, signalPeriod, rocMAType, signalMAType));
        return (result.Align(result.KST), result.Align(result.KSTSignal));
    }

    /// <summary>Kurtosis, for each bar. See <see cref="TAMath"/>.Kurtosis.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of trailing values in the window (default 30; range 4..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Kurtosis(this Prices prices, int timePeriod = 30)
    {
        KurtosisResult result = Checked(TAMath.Kurtosis(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Klinger Volume Oscillator, for each bar. See <see cref="TAMath"/>.Kvo.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">Period of the faster smoothing of the volume force (default 34; range 2..100000).</param>
    /// <param name="slowPeriod">Period of the slower smoothing of the volume force (default 55; range 2..100000).</param>
    /// <param name="signalPeriod">Smoothing period of the trigger line (default 13; range 2..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] KVO, double[] KVOSignal) Kvo(this Prices prices, int fastPeriod = 34, int slowPeriod = 55, int signalPeriod = 13)
    {
        KvoResult result = Checked(TAMath.Kvo(0, prices.Count - 1, prices.High, prices.Low, prices.Close, prices.Volume, fastPeriod, slowPeriod, signalPeriod));
        return (result.Align(result.KVO), result.Align(result.KVOSignal));
    }

    /// <summary>Linear Regression, for each bar. See <see cref="TAMath"/>.LinearReg.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the linear regression (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] LinearReg(this Prices prices, int timePeriod = 14)
    {
        LinearRegResult result = Checked(TAMath.LinearReg(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Linear Regression Angle, for each bar. See <see cref="TAMath"/>.LinearRegAngle.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the linear regression (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] LinearRegAngle(this Prices prices, int timePeriod = 14)
    {
        LinearRegAngleResult result = Checked(TAMath.LinearRegAngle(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Linear Regression Intercept, for each bar. See <see cref="TAMath"/>.LinearRegIntercept.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] LinearRegIntercept(this Prices prices, int timePeriod = 14)
    {
        LinearRegInterceptResult result = Checked(TAMath.LinearRegIntercept(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Linear Regression Slope, for each bar. See <see cref="TAMath"/>.LinearRegSlope.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] LinearRegSlope(this Prices prices, int timePeriod = 14)
    {
        LinearRegSlopeResult result = Checked(TAMath.LinearRegSlope(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Moving Average Envelope, for each bar. See <see cref="TAMath"/>.MaEnv.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Periods of the moving average (default 20; range 1..10000).</param>
    /// <param name="percentUp">Percent of the moving average added to form the upper band (default 10).</param>
    /// <param name="percentDn">Percent of the moving average subtracted to form the lower band (default 10).</param>
    /// <param name="maType">Moving-average type for the middle band (default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] RealUpperBand, double[] RealMiddleBand, double[] RealLowerBand) MaEnv(this Prices prices, int timePeriod = 20, double percentUp = 10.0, double percentDn = 10.0, MAType maType = MAType.Sma)
    {
        MaEnvResult result = Checked(TAMath.MaEnv(0, prices.Count - 1, prices.Close, timePeriod, percentUp, percentDn, maType));
        return (result.Align(result.RealUpperBand), result.Align(result.RealMiddleBand), result.Align(result.RealLowerBand));
    }

    /// <summary>Moving Average Convergence Divergence, for each bar. See <see cref="TAMath"/>.Macd.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="optInFastPeriod">The number of periods for the fast EMA (default: 12).</param>
    /// <param name="optInSlowPeriod">The number of periods for the slow EMA (default: 26).</param>
    /// <param name="optInSignalPeriod">The number of periods for the signal line EMA (default: 9).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] MacdValue, double[] MacdSignal, double[] MacdHist) Macd(this Prices prices, int optInFastPeriod = 12, int optInSlowPeriod = 26, int optInSignalPeriod = 9)
    {
        MacdResult result = Checked(TAMath.Macd(0, prices.Count - 1, prices.Close, optInFastPeriod, optInSlowPeriod, optInSignalPeriod));
        return (result.Align(result.MacdValue), result.Align(result.MacdSignal), result.Align(result.MacdHist));
    }

    /// <summary>MACD with Controllable Averages, for each bar. See <see cref="TAMath"/>.MacdExt.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">The number of periods for the fast moving average (default: 12).</param>
    /// <param name="fastMAType">The type of moving average to use for the fast MA (default: Simple MA).</param>
    /// <param name="slowPeriod">The number of periods for the slow moving average (default: 26).</param>
    /// <param name="slowMAType">The type of moving average to use for the slow MA (default: Simple MA).</param>
    /// <param name="signalPeriod">The number of periods for the signal line (default: 9).</param>
    /// <param name="signalMAType">The type of moving average to use for the signal line (default: Simple MA).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] MACD, double[] MACDSignal, double[] MACDHist) MacdExt(this Prices prices, int fastPeriod = 12, MAType fastMAType = MAType.Sma, int slowPeriod = 26, MAType slowMAType = MAType.Sma, int signalPeriod = 9, MAType signalMAType = MAType.Sma)
    {
        MacdExtResult result = Checked(TAMath.MacdExt(0, prices.Count - 1, prices.Close, fastPeriod, fastMAType, slowPeriod, slowMAType, signalPeriod, signalMAType));
        return (result.Align(result.MACD), result.Align(result.MACDSignal), result.Align(result.MACDHist));
    }

    /// <summary>MACD Fixed 12/26, for each bar. See <see cref="TAMath"/>.MacdFix.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="signalPeriod">The number of periods for the signal line EMA (default: 9).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] MACD, double[] MACDSignal, double[] MACDHist) MacdFix(this Prices prices, int signalPeriod = 9)
    {
        MacdFixResult result = Checked(TAMath.MacdFix(0, prices.Count - 1, prices.Close, signalPeriod));
        return (result.Align(result.MACD), result.Align(result.MACDSignal), result.Align(result.MACDHist));
    }

    /// <summary>MACD-V, Volatility Normalised, for each bar. See <see cref="TAMath"/>.Macdv.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">Period of the fast EMA (default 12; range 2..100000).</param>
    /// <param name="slowPeriod">Period of the slow EMA and of the Average True Range (default 26; range 2..100000).</param>
    /// <param name="signalPeriod">Smoothing period of the signal line (default 9; range 1..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] MACDV, double[] MACDVSignal, double[] MACDVHist) Macdv(this Prices prices, int fastPeriod = 12, int slowPeriod = 26, int signalPeriod = 9)
    {
        MacdvResult result = Checked(TAMath.Macdv(0, prices.Count - 1, prices.High, prices.Low, prices.Close, fastPeriod, slowPeriod, signalPeriod));
        return (result.Align(result.MACDV), result.Align(result.MACDVSignal), result.Align(result.MACDVHist));
    }

    /// <summary>MESA Adaptive Moving Average, for each bar. See <see cref="TAMath"/>.Mama.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] MAMA, double[] FAMA) Mama(this Prices prices)
    {
        MamaResult result = Checked(TAMath.Mama(0, prices.Count - 1, prices.Close));
        return (result.Align(result.MAMA), result.Align(result.FAMA));
    }

    /// <summary>MESA Adaptive Moving Average, for each bar. See <see cref="TAMath"/>.Mama.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastLimit">The fast limit parameter for adaptation speed (default: 0.5).</param>
    /// <param name="slowLimit">The slow limit parameter for adaptation speed (default: 0.05).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] MAMA, double[] FAMA) Mama(this Prices prices, double fastLimit, double slowLimit)
    {
        MamaResult result = Checked(TAMath.Mama(0, prices.Count - 1, prices.Close, fastLimit, slowLimit));
        return (result.Align(result.MAMA), result.Align(result.FAMA));
    }

    /// <summary>Market Facilitation Index, for each bar. See <see cref="TAMath"/>.MarketFi.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MarketFi(this Prices prices)
    {
        MarketFiResult result = Checked(TAMath.MarketFi(0, prices.Count - 1, prices.High, prices.Low, prices.Volume));
        return result.Align(result.Real);
    }

    /// <summary>Mass Index, for each bar. See <see cref="TAMath"/>.Massi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">Number of bars in each of the two exponential averages of the high-low range (default 9; range 2..100000).</param>
    /// <param name="slowPeriod">Number of bars the ratio is summed over (default 25; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Massi(this Prices prices, int fastPeriod = 9, int slowPeriod = 25)
    {
        MassiResult result = Checked(TAMath.Massi(0, prices.Count - 1, prices.High, prices.Low, fastPeriod, slowPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Highest Value, for each bar. See <see cref="TAMath"/>.Max.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to look back for finding the maximum value.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Max(this Prices prices, int timePeriod = 30)
    {
        MaxResult result = Checked(TAMath.Max(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>McGinley Dynamic, for each bar. See <see cref="TAMath"/>.Mcgd.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The N of the step's denominator (default 14; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Mcgd(this Prices prices, int timePeriod = 14)
    {
        McgdResult result = Checked(TAMath.Mcgd(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Median Price, for each bar. See <see cref="TAMath"/>.MedPrice.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MedPrice(this Prices prices)
    {
        MedPriceResult result = Checked(TAMath.MedPrice(0, prices.Count - 1, prices.High, prices.Low));
        return result.Align(result.Real);
    }

    /// <summary>Median, for each bar. See <see cref="TAMath"/>.Median.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of trailing values in the window (default 30; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Median(this Prices prices, int timePeriod = 30)
    {
        MedianResult result = Checked(TAMath.Median(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Money Flow Index, for each bar. See <see cref="TAMath"/>.Mfi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Mfi(this Prices prices, int timePeriod = 14)
    {
        MfiResult result = Checked(TAMath.Mfi(0, prices.Count - 1, prices.High, prices.Low, prices.Close, prices.Volume, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Midpoint over Period, for each bar. See <see cref="TAMath"/>.MidPoint.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to look back for calculating the midpoint (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MidPoint(this Prices prices, int timePeriod = 14)
    {
        MidPointResult result = Checked(TAMath.MidPoint(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Midpoint Price over Period, for each bar. See <see cref="TAMath"/>.MidPrice.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to look back for calculating the midprice.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MidPrice(this Prices prices, int timePeriod = 14)
    {
        MidPriceResult result = Checked(TAMath.MidPrice(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Lowest Value, for each bar. See <see cref="TAMath"/>.Min.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to look back for finding the minimum value.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Min(this Prices prices, int timePeriod = 30)
    {
        MinResult result = Checked(TAMath.Min(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Lowest and Highest Values, for each bar. See <see cref="TAMath"/>.MinMax.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to look back for finding the minimum and maximum values (default: 30).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] Min, double[] Max) MinMax(this Prices prices, int timePeriod = 30)
    {
        MinMaxResult result = Checked(TAMath.MinMax(0, prices.Count - 1, prices.Close, timePeriod));
        return (result.Align(result.Min), result.Align(result.Max));
    }

    /// <summary>Minus Directional Indicator, for each bar. See <see cref="TAMath"/>.MinusDI.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MinusDI(this Prices prices)
    {
        MinusDIResult result = Checked(TAMath.MinusDI(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Minus Directional Indicator, for each bar. See <see cref="TAMath"/>.MinusDI.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MinusDI(this Prices prices, int timePeriod)
    {
        MinusDIResult result = Checked(TAMath.MinusDI(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Minus Directional Movement, for each bar. See <see cref="TAMath"/>.MinusDM.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MinusDM(this Prices prices, int timePeriod = 14)
    {
        MinusDMResult result = Checked(TAMath.MinusDM(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Momentum, for each bar. See <see cref="TAMath"/>.Mom.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the momentum calculation. Default is 10.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Mom(this Prices prices, int timePeriod = 10)
    {
        MomResult result = Checked(TAMath.Mom(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Moving Average, for each bar. See <see cref="TAMath"/>.MovingAverage.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 30).</param>
    /// <param name="maType">The type of moving average to calculate (default: SMA).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] MovingAverage(this Prices prices, int timePeriod = 30, MAType maType = MAType.Sma)
    {
        MovingAverageResult result = Checked(TAMath.MovingAverage(0, prices.Count - 1, prices.Close, timePeriod, maType));
        return result.Align(result.Real);
    }

    /// <summary>Normalized Average True Range, for each bar. See <see cref="TAMath"/>.Natr.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the average (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Natr(this Prices prices, int timePeriod = 14)
    {
        NatrResult result = Checked(TAMath.Natr(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Negative Volume Index, for each bar. See <see cref="TAMath"/>.Nvi.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Nvi(this Prices prices)
    {
        NviResult result = Checked(TAMath.Nvi(0, prices.Count - 1, prices.Close, prices.Volume));
        return result.Align(result.Real);
    }

    /// <summary>On Balance Volume, for each bar. See <see cref="TAMath"/>.Obv.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Obv(this Prices prices)
    {
        ObvResult result = Checked(TAMath.Obv(0, prices.Count - 1, prices.Close, prices.Volume));
        return result.Align(result.Real);
    }

    /// <summary>Bollinger %B, for each bar. See <see cref="TAMath"/>.PercentB.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Periods for the MA and standard deviation (default 20; range 2..10000).</param>
    /// <param name="nbDevUp">Standard-deviation multiplier for the upper band (default 2).</param>
    /// <param name="nbDevDn">Standard-deviation multiplier for the lower band (default 2).</param>
    /// <param name="maType">Moving-average type for the middle band (default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] PercentB(this Prices prices, int timePeriod = 20, double nbDevUp = 2.0, double nbDevDn = 2.0, MAType maType = MAType.Sma)
    {
        PercentBResult result = Checked(TAMath.PercentB(0, prices.Count - 1, prices.Close, timePeriod, nbDevUp, nbDevDn, maType));
        return result.Align(result.Real);
    }

    /// <summary>Percent Rank, for each bar. See <see cref="TAMath"/>.PercentRank.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of preceding values the current value is ranked against (default 100; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] PercentRank(this Prices prices, int timePeriod = 100)
    {
        PercentRankResult result = Checked(TAMath.PercentRank(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Percentile, for each bar. See <see cref="TAMath"/>.Percentile.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the trailing window (default 100; range 2..10000).</param>
    /// <param name="percentile">Percentage position within the sorted window (default 50; range 0..100).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Percentile(this Prices prices, int timePeriod = 100, double percentile = 50.0)
    {
        PercentileResult result = Checked(TAMath.Percentile(0, prices.Count - 1, prices.Close, timePeriod, percentile));
        return result.Align(result.Real);
    }

    /// <summary>Plus Directional Indicator, for each bar. See <see cref="TAMath"/>.PlusDI.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] PlusDI(this Prices prices)
    {
        PlusDIResult result = Checked(TAMath.PlusDI(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Plus Directional Indicator, for each bar. See <see cref="TAMath"/>.PlusDI.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] PlusDI(this Prices prices, int timePeriod)
    {
        PlusDIResult result = Checked(TAMath.PlusDI(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Plus Directional Movement, for each bar. See <see cref="TAMath"/>.PlusDM.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] PlusDM(this Prices prices, int timePeriod = 14)
    {
        PlusDMResult result = Checked(TAMath.PlusDM(0, prices.Count - 1, prices.High, prices.Low, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Percentage Price Oscillator, for each bar. See <see cref="TAMath"/>.Ppo.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">The number of periods for the fast moving average (default: 12).</param>
    /// <param name="slowPeriod">The number of periods for the slow moving average (default: 26).</param>
    /// <param name="maType">The type of moving average to use (default: Simple Moving Average).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ppo(this Prices prices, int fastPeriod = 12, int slowPeriod = 26, MAType maType = MAType.Sma)
    {
        PpoResult result = Checked(TAMath.Ppo(0, prices.Count - 1, prices.Close, fastPeriod, slowPeriod, maType));
        return result.Align(result.Real);
    }

    /// <summary>Premier Stochastic Oscillator, for each bar. See <see cref="TAMath"/>.Pso.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastKPeriod">Time period for building the Fast-K line (default 8; range 1..100000).</param>
    /// <param name="emaPeriod">Period of each of the two smoothing passes (default 5; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Pso(this Prices prices, int fastKPeriod = 8, int emaPeriod = 5)
    {
        PsoResult result = Checked(TAMath.Pso(0, prices.Count - 1, prices.High, prices.Low, prices.Close, fastKPeriod, emaPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Psychological Line, for each bar. See <see cref="TAMath"/>.Psy.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of trailing bar-to-bar changes counted (default 12; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Psy(this Prices prices, int timePeriod = 12)
    {
        PsyResult result = Checked(TAMath.Psy(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Positive Volume Index, for each bar. See <see cref="TAMath"/>.Pvi.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Pvi(this Prices prices)
    {
        PviResult result = Checked(TAMath.Pvi(0, prices.Count - 1, prices.Close, prices.Volume));
        return result.Align(result.Real);
    }

    /// <summary>Percentage Volume Oscillator, for each bar. See <see cref="TAMath"/>.Pvo.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">Period of the fast MA (default 12; range 2..10000).</param>
    /// <param name="slowPeriod">Period of the slow MA (default 26; range 2..10000).</param>
    /// <param name="maType">Moving average type used for both MAs (default 1 = EMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; <c>MAType.DEFAULT</c> (or <c>(MAType)int.MinValue</c>) selects the default).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Pvo(this Prices prices, int fastPeriod = 12, int slowPeriod = 26, MAType maType = MAType.Ema)
    {
        PvoResult result = Checked(TAMath.Pvo(0, prices.Count - 1, prices.Volume, fastPeriod, slowPeriod, maType));
        return result.Align(result.Real);
    }

    /// <summary>Price Volume Trend, for each bar. See <see cref="TAMath"/>.Pvt.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Pvt(this Prices prices)
    {
        PvtResult result = Checked(TAMath.Pvt(0, prices.Count - 1, prices.Close, prices.Volume));
        return result.Align(result.Real);
    }

    /// <summary>Qstick, for each bar. See <see cref="TAMath"/>.QStick.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars averaged. Default 10, matching Tulip Indicators and pandas-ta-classic. Other packages differ: TraderEvolution documents 1, and AmiBroker community code commonly uses 8 (default 10; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] QStick(this Prices prices, int timePeriod = 10)
    {
        QStickResult result = Checked(TAMath.QStick(0, prices.Count - 1, prices.Open, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Wilder's Moving Average, for each bar. See <see cref="TAMath"/>.Rma.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the seed window, and the reciprocal of the smoothing factor (default 30; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Rma(this Prices prices, int timePeriod = 30)
    {
        RmaResult result = Checked(TAMath.Rma(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Rate of Change, for each bar. See <see cref="TAMath"/>.Roc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the ROC calculation. Default is 10.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Roc(this Prices prices, int timePeriod = 10)
    {
        RocResult result = Checked(TAMath.Roc(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Rate of Change Percentage, for each bar. See <see cref="TAMath"/>.RocP.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the ROCP calculation. Default is 10.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] RocP(this Prices prices, int timePeriod = 10)
    {
        RocPResult result = Checked(TAMath.RocP(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Rate of Change Ratio, for each bar. See <see cref="TAMath"/>.RocR.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 10).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] RocR(this Prices prices, int timePeriod = 10)
    {
        RocRResult result = Checked(TAMath.RocR(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Rate of Change Ratio, 100 Scale, for each bar. See <see cref="TAMath"/>.RocR100.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation (default: 10).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] RocR100(this Prices prices, int timePeriod = 10)
    {
        RocR100Result result = Checked(TAMath.RocR100(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Rogers-Satchell Volatility, for each bar. See <see cref="TAMath"/>.RogersSatchell.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the window. <c>n = 1</c> is the paper's own single-bar estimator (default 10; range 1..100000).</param>
    /// <param name="annualization">Periods per year. Pass 1 for the per-bar figure (default 252; minimum 0).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] RogersSatchell(this Prices prices, int timePeriod = 10, double annualization = 252.0)
    {
        RogersSatchellResult result = Checked(TAMath.RogersSatchell(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, timePeriod, annualization));
        return result.Align(result.Real);
    }

    /// <summary>Relative Strength Index, for each bar. See <see cref="TAMath"/>.Rsi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the RSI calculation. Default is 14.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Rsi(this Prices prices, int timePeriod = 14)
    {
        RsiResult result = Checked(TAMath.Rsi(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Relative Volatility Index, for each bar. See <see cref="TAMath"/>.Rvi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Wilder smoothing period applied to both legs (default 14; range 1..100000).</param>
    /// <param name="stdDevPeriod">Number of trailing values the standard deviation spans (default 10; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Rvi(this Prices prices, int timePeriod = 14, int stdDevPeriod = 10)
    {
        RviResult result = Checked(TAMath.Rvi(0, prices.Count - 1, prices.Close, timePeriod, stdDevPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Relative Volatility Index, Refined, for each bar. See <see cref="TAMath"/>.Rvir.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Wilder smoothing period applied to both legs of both indices (default 14; range 1..100000).</param>
    /// <param name="stdDevPeriod">Number of trailing values each standard deviation spans (default 10; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Rvir(this Prices prices, int timePeriod = 14, int stdDevPeriod = 10)
    {
        RvirResult result = Checked(TAMath.Rvir(0, prices.Count - 1, prices.High, prices.Low, timePeriod, stdDevPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Relative Volume, for each bar. See <see cref="TAMath"/>.Rvol.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of preceding bars averaged to form the baseline (default 20; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Rvol(this Prices prices, int timePeriod = 20)
    {
        RvolResult result = Checked(TAMath.Rvol(0, prices.Count - 1, prices.Volume, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Parabolic SAR, for each bar. See <see cref="TAMath"/>.Sar.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="acceleration">The acceleration factor (default: 0.02).</param>
    /// <param name="maximum">The maximum acceleration factor (default: 0.2).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Sar(this Prices prices, double acceleration = 0.02, double maximum = 0.2)
    {
        SarResult result = Checked(TAMath.Sar(0, prices.Count - 1, prices.High, prices.Low, acceleration, maximum));
        return result.Align(result.Real);
    }

    /// <summary>Parabolic SAR Extended, for each bar. See <see cref="TAMath"/>.SarExt.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="startValue">The starting value for the SAR (default: 0.0).</param>
    /// <param name="offsetOnReverse">The offset on reverse (default: 0.0).</param>
    /// <param name="accelerationInitLong">The initial acceleration for long positions (default: 0.02).</param>
    /// <param name="accelerationLong">The acceleration increment for long positions (default: 0.02).</param>
    /// <param name="accelerationMaxLong">The maximum acceleration for long positions (default: 0.2).</param>
    /// <param name="accelerationInitShort">The initial acceleration for short positions (default: 0.02).</param>
    /// <param name="accelerationShort">The acceleration increment for short positions (default: 0.02).</param>
    /// <param name="accelerationMaxShort">The maximum acceleration for short positions (default: 0.2).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] SarExt(this Prices prices, double startValue = 0.0, double offsetOnReverse = 0.0, double accelerationInitLong = 0.02, double accelerationLong = 0.02, double accelerationMaxLong = 0.2, double accelerationInitShort = 0.02, double accelerationShort = 0.02, double accelerationMaxShort = 0.2)
    {
        SarExtResult result = Checked(TAMath.SarExt(0, prices.Count - 1, prices.High, prices.Low, startValue, offsetOnReverse, accelerationInitLong, accelerationLong, accelerationMaxLong, accelerationInitShort, accelerationShort, accelerationMaxShort));
        return result.Align(result.Real);
    }

    /// <summary>Sharpe Ratio, for each bar. See <see cref="TAMath"/>.Sharpe.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of returns in the window; one price more is read (default 20; range 2..100000).</param>
    /// <param name="riskFreeRate">Risk-free return per bar, subtracted from each return (default 0).</param>
    /// <param name="annualization">Bars per year; the per-bar ratio is multiplied by its square root (default 252; minimum 0).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Sharpe(this Prices prices, int timePeriod = 20, double riskFreeRate = 0.0, double annualization = 252.0)
    {
        SharpeResult result = Checked(TAMath.Sharpe(0, prices.Count - 1, prices.Close, timePeriod, riskFreeRate, annualization));
        return result.Align(result.Real);
    }

    /// <summary>Swing Index, for each bar. See <see cref="TAMath"/>.Si.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="limitMove">Limit move, the largest one-bar price move the index is scaled against, in price units (default 3; minimum 0.00000001).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Si(this Prices prices, double limitMove = 3.0)
    {
        SiResult result = Checked(TAMath.Si(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, limitMove));
        return result.Align(result.Real);
    }

    /// <summary>Skewness, for each bar. See <see cref="TAMath"/>.Skew.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of trailing values in the window (default 30; range 3..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Skew(this Prices prices, int timePeriod = 30)
    {
        SkewResult result = Checked(TAMath.Skew(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Simple Moving Average, for each bar. See <see cref="TAMath"/>.Sma.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the moving average calculation. Default is 30.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Sma(this Prices prices, int timePeriod = 30)
    {
        SmaResult result = Checked(TAMath.Sma(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Stochastic Momentum Index, for each bar. See <see cref="TAMath"/>.Smi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Period of the high/low range (default 13; range 2..100000).</param>
    /// <param name="fastPeriod">Period of the second smoothing, applied to the first (default 2; range 2..100000).</param>
    /// <param name="slowPeriod">Period of the first smoothing, applied to the raw momentum (default 25; range 2..100000).</param>
    /// <param name="signalPeriod">Smoothing period of the signal line (default 9; range 2..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] SMI, double[] SMISignal) Smi(this Prices prices, int timePeriod = 13, int fastPeriod = 2, int slowPeriod = 25, int signalPeriod = 9)
    {
        SmiResult result = Checked(TAMath.Smi(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod, fastPeriod, slowPeriod, signalPeriod));
        return (result.Align(result.SMI), result.Align(result.SMISignal));
    }

    /// <summary>Sortino Ratio, for each bar. See <see cref="TAMath"/>.Sortino.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of returns in the window; one price more is read (default 20; range 2..100000).</param>
    /// <param name="mar">Minimum acceptable return per bar; returns below it are the downside (default 0).</param>
    /// <param name="annualization">Bars per year; the per-bar ratio is multiplied by its square root (default 252; minimum 0).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Sortino(this Prices prices, int timePeriod = 20, double mar = 0.0, double annualization = 252.0)
    {
        SortinoResult result = Checked(TAMath.Sortino(0, prices.Count - 1, prices.Close, timePeriod, mar, annualization));
        return result.Align(result.Real);
    }

    /// <summary>TTM Squeeze Momentum, for each bar. See <see cref="TAMath"/>.SqzMom.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="bbPeriod">Number of bars in the Bollinger Band window (default 20; range 2..100000).</param>
    /// <param name="nbDev">Number of standard deviations the Bollinger Bands are placed at (default 2; minimum 0).</param>
    /// <param name="kcPeriod">Number of bars in the Keltner Channel, the true-range mean and the regression (default 20; range 2..100000).</param>
    /// <param name="factorWide">Keltner width, in true-range means, of the widest channel (default 2; minimum 0).</param>
    /// <param name="factorNormal">Keltner width of the classic channel (default 1.5; minimum 0).</param>
    /// <param name="factorNarrow">Keltner width of the tightest channel (default 1; minimum 0).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] Momentum, int[] Squeeze) SqzMom(this Prices prices, int bbPeriod = 20, double nbDev = 2.0, int kcPeriod = 20, double factorWide = 2.0, double factorNormal = 1.5, double factorNarrow = 1.0)
    {
        SqzMomResult result = Checked(TAMath.SqzMom(0, prices.Count - 1, prices.High, prices.Low, prices.Close, bbPeriod, nbDev, kcPeriod, factorWide, factorNormal, factorNarrow));
        return (result.Align(result.Momentum), result.Align(result.Squeeze));
    }

    /// <summary>SuperSmoother Filter, for each bar. See <see cref="TAMath"/>.Ssf.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Critical period: the wavelength that divides the pass band and the reject band (default 10; range 1..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ssf(this Prices prices, int timePeriod = 10)
    {
        SsfResult result = Checked(TAMath.Ssf(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Schaff Trend Cycle, for each bar. See <see cref="TAMath"/>.Stc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastPeriod">Period of the fast EMA (default 23; range 2..100000).</param>
    /// <param name="slowPeriod">Period of the slow EMA (default 50; range 2..100000).</param>
    /// <param name="cyclePeriod">Window of both stochastic stages (default 10; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Stc(this Prices prices, int fastPeriod = 23, int slowPeriod = 50, int cyclePeriod = 10)
    {
        StcResult result = Checked(TAMath.Stc(0, prices.Count - 1, prices.Close, fastPeriod, slowPeriod, cyclePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Standard Deviation, for each bar. See <see cref="TAMath"/>.StdDev.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation.</param>
    /// <param name="nbDev">The number of standard deviations to scale the output by.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] StdDev(this Prices prices, int timePeriod = 5, double nbDev = 1.0)
    {
        StdDevResult result = Checked(TAMath.StdDev(0, prices.Count - 1, prices.Close, timePeriod, nbDev));
        return result.Align(result.Real);
    }

    /// <summary>Stochastic Oscillator, for each bar. See <see cref="TAMath"/>.Stoch.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastKPeriod">The number of periods for %K calculation (default: 5).</param>
    /// <param name="slowKPeriod">The smoothing period for %K to get Slow %K (default: 3).</param>
    /// <param name="slowKMAType">The type of moving average for Slow %K smoothing (default: Simple MA).</param>
    /// <param name="slowDPeriod">The smoothing period for Slow %K to get Slow %D (default: 3).</param>
    /// <param name="slowDMAType">The type of moving average for Slow %D smoothing (default: Simple MA).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] SlowK, double[] SlowD) Stoch(this Prices prices, int fastKPeriod = 5, int slowKPeriod = 3, MAType slowKMAType = MAType.Sma, int slowDPeriod = 3, MAType slowDMAType = MAType.Sma)
    {
        StochResult result = Checked(TAMath.Stoch(0, prices.Count - 1, prices.High, prices.Low, prices.Close, fastKPeriod, slowKPeriod, slowKMAType, slowDPeriod, slowDMAType));
        return (result.Align(result.SlowK), result.Align(result.SlowD));
    }

    /// <summary>Stochastic Fast, for each bar. See <see cref="TAMath"/>.StochF.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="fastKPeriod">The number of periods for Fast %K calculation (default: 5).</param>
    /// <param name="fastDPeriod">The smoothing period for Fast %K to get Fast %D (default: 3).</param>
    /// <param name="fastDMAType">The type of moving average for Fast %D calculation (default: Simple MA).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] FastK, double[] FastD) StochF(this Prices prices, int fastKPeriod = 5, int fastDPeriod = 3, MAType fastDMAType = MAType.Sma)
    {
        StochFResult result = Checked(TAMath.StochF(0, prices.Count - 1, prices.High, prices.Low, prices.Close, fastKPeriod, fastDPeriod, fastDMAType));
        return (result.Align(result.FastK), result.Align(result.FastD));
    }

    /// <summary>Stochastic RSI, for each bar. See <see cref="TAMath"/>.StochRsi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for RSI calculation (default: 14).</param>
    /// <param name="fastKPeriod">The number of periods for stochastic %K calculation (default: 5).</param>
    /// <param name="fastDPeriod">The smoothing period for %K to get %D (default: 3).</param>
    /// <param name="fastDMAType">The type of moving average for %D calculation (default: Simple MA).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] FastK, double[] FastD) StochRsi(this Prices prices, int timePeriod = 14, int fastKPeriod = 5, int fastDPeriod = 3, MAType fastDMAType = MAType.Sma)
    {
        StochRsiResult result = Checked(TAMath.StochRsi(0, prices.Count - 1, prices.Close, timePeriod, fastKPeriod, fastDPeriod, fastDMAType));
        return (result.Align(result.FastK), result.Align(result.FastD));
    }

    /// <summary>Summation, for each bar. See <see cref="TAMath"/>.Sum.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to sum.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Sum(this Prices prices, int timePeriod = 30)
    {
        SumResult result = Checked(TAMath.Sum(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Supertrend, for each bar. See <see cref="TAMath"/>.Supertrend.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Smoothing period of the Average True Range (default 10; range 2..100000).</param>
    /// <param name="multiplier">Multiplier applied to the Average True Range to set the band width (default 3; minimum 0).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] SupertrendValue, int[] Trend) Supertrend(this Prices prices, int timePeriod = 10, double multiplier = 3.0)
    {
        SupertrendResult result = Checked(TAMath.Supertrend(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod, multiplier));
        return (result.Align(result.SupertrendValue), result.Align(result.Trend));
    }

    /// <summary>Swiss Army Knife: Two-Pole High-Pass, for each bar. See <see cref="TAMath"/>.Swak2Php.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Cutoff period; cycles longer than it are removed, cycles shorter pass (default 20; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Swak2Php(this Prices prices, int timePeriod = 20)
    {
        Swak2PhpResult result = Checked(TAMath.Swak2Php(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Swiss Army Knife: Band-Pass, for each bar. See <see cref="TAMath"/>.SwakBp.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Centre period of the band; the filter passes this one untouched (default 20; range 5..2000).</param>
    /// <param name="delta">Half-bandwidth as a fraction of the centre period; smaller is a narrower band and a longer settling transient (default 0.1; range 0.05..0.5).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] SwakBp(this Prices prices, int timePeriod = 20, double delta = 0.1)
    {
        SwakBpResult result = Checked(TAMath.SwakBp(0, prices.Count - 1, prices.Close, timePeriod, delta));
        return result.Align(result.Real);
    }

    /// <summary>Swiss Army Knife: Butterworth, for each bar. See <see cref="TAMath"/>.SwakButter.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more (default 20; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] SwakButter(this Prices prices, int timePeriod = 20)
    {
        SwakButterResult result = Checked(TAMath.SwakButter(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Swiss Army Knife: Gaussian, for each bar. See <see cref="TAMath"/>.SwakGauss.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more (default 20; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] SwakGauss(this Prices prices, int timePeriod = 20)
    {
        SwakGaussResult result = Checked(TAMath.SwakGauss(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Swiss Army Knife: High-Pass, for each bar. See <see cref="TAMath"/>.SwakHp.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Cutoff period; cycles longer than it are removed, cycles shorter pass (default 20; range 5..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] SwakHp(this Prices prices, int timePeriod = 20)
    {
        SwakHpResult result = Checked(TAMath.SwakHp(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>T3 Moving Average, for each bar. See <see cref="TAMath"/>.T3.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the T3 calculation. Default is 5.</param>
    /// <param name="vFactor">The volume factor (0-1) that controls the smoothing. Default is 0.7.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] T3(this Prices prices, int timePeriod = 5, double vFactor = 0.7)
    {
        T3Result result = Checked(TAMath.T3(0, prices.Count - 1, prices.Close, timePeriod, vFactor));
        return result.Align(result.Real);
    }

    /// <summary>Triple Exponential Moving Average, for each bar. See <see cref="TAMath"/>.Tema.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the TEMA calculation. Default is 30.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Tema(this Prices prices, int timePeriod = 30)
    {
        TemaResult result = Checked(TAMath.Tema(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Triangular Moving Average, for each bar. See <see cref="TAMath"/>.Trima.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the TRIMA calculation. Default is 30.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Trima(this Prices prices, int timePeriod = 30)
    {
        TrimaResult result = Checked(TAMath.Trima(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>TRIX, for each bar. See <see cref="TAMath"/>.Trix.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the exponential moving average (default: 30).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Trix(this Prices prices, int timePeriod = 30)
    {
        TrixResult result = Checked(TAMath.Trix(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>True Range, for each bar. See <see cref="TAMath"/>.TrueRange.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] TrueRange(this Prices prices)
    {
        TrueRangeResult result = Checked(TAMath.TrueRange(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Time Series Forecast, for each bar. See <see cref="TAMath"/>.Tsf.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the linear regression (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Tsf(this Prices prices, int timePeriod = 14)
    {
        TsfResult result = Checked(TAMath.Tsf(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>True Strength Index, for each bar. See <see cref="TAMath"/>.Tsi.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="firstPeriod">Period of the first smoothing, applied to the raw momentum (default 25; range 2..100000).</param>
    /// <param name="secondPeriod">Period of the second smoothing, applied to the first (default 13; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Tsi(this Prices prices, int firstPeriod = 25, int secondPeriod = 13)
    {
        TsiResult result = Checked(TAMath.Tsi(0, prices.Count - 1, prices.Close, firstPeriod, secondPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Typical Price, for each bar. See <see cref="TAMath"/>.TypPrice.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] TypPrice(this Prices prices)
    {
        TypPriceResult result = Checked(TAMath.TypPrice(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Ulcer Index, for each bar. See <see cref="TAMath"/>.Ulcer.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Bars in each window (default 14; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Ulcer(this Prices prices, int timePeriod = 14)
    {
        UlcerResult result = Checked(TAMath.Ulcer(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Ulcer Index over a Rolling High, for each bar. See <see cref="TAMath"/>.UlcerRoll.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Bars in the rolling high, and drawdowns in the mean (default 14; range 2..10000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] UlcerRoll(this Prices prices, int timePeriod = 14)
    {
        UlcerRollResult result = Checked(TAMath.UlcerRoll(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Ultimate Oscillator, for each bar. See <see cref="TAMath"/>.UltOsc.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod1">The first time period (short-term, default: 7).</param>
    /// <param name="timePeriod2">The second time period (intermediate-term, default: 14).</param>
    /// <param name="timePeriod3">The third time period (long-term, default: 28).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] UltOsc(this Prices prices, int timePeriod1 = 7, int timePeriod2 = 14, int timePeriod3 = 28)
    {
        UltOscResult result = Checked(TAMath.UltOsc(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod1, timePeriod2, timePeriod3));
        return result.Align(result.Real);
    }

    /// <summary>Variance, for each bar. See <see cref="TAMath"/>.Variance.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the calculation.</param>
    /// <param name="nbDev">The scaling factor for the output (typically 1.0).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Variance(this Prices prices, int timePeriod = 5, double nbDev = 1.0)
    {
        VarianceResult result = Checked(TAMath.Variance(0, prices.Count - 1, prices.Close, timePeriod, nbDev));
        return result.Align(result.Real);
    }

    /// <summary>Vertical Horizontal Filter, for each bar. See <see cref="TAMath"/>.Vhf.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of trailing closes spanned by the range (default 28; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Vhf(this Prices prices, int timePeriod = 28)
    {
        VhfResult result = Checked(TAMath.Vhf(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Variable Index Dynamic Average, for each bar. See <see cref="TAMath"/>.Vidya.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The EMA length whose alpha the CMO scales (default 12; range 1..100000).</param>
    /// <param name="cmoPeriod">Number of trailing price changes in the CMO (default 9; range 2..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Vidya(this Prices prices, int timePeriod = 12, int cmoPeriod = 9)
    {
        VidyaResult result = Checked(TAMath.Vidya(0, prices.Count - 1, prices.Close, timePeriod, cmoPeriod));
        return result.Align(result.Real);
    }

    /// <summary>Vortex Indicator, for each bar. See <see cref="TAMath"/>.Vortex.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the rolling sums (default 14; range 1..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] PlusVI, double[] MinusVI) Vortex(this Prices prices, int timePeriod = 14)
    {
        VortexResult result = Checked(TAMath.Vortex(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return (result.Align(result.PlusVI), result.Align(result.MinusVI));
    }

    /// <summary>Volume Weighted Average Price, for each bar. See <see cref="TAMath"/>.Vwap.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Vwap(this Prices prices)
    {
        VwapResult result = Checked(TAMath.Vwap(0, prices.Count - 1, prices.High, prices.Low, prices.Close, prices.Volume));
        return result.Align(result.Real);
    }

    /// <summary>Volume Weighted Moving Average, for each bar. See <see cref="TAMath"/>.Vwma.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the weighting window (default 30; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Vwma(this Prices prices, int timePeriod = 30)
    {
        VwmaResult result = Checked(TAMath.Vwma(0, prices.Count - 1, prices.Close, prices.Volume, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Williams Accumulation/Distribution, for each bar. See <see cref="TAMath"/>.Wad.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Wad(this Prices prices)
    {
        WadResult result = Checked(TAMath.Wad(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>WaveTrend Oscillator, for each bar. See <see cref="TAMath"/>.WaveTrend.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="channelPeriod">Period of the price channel, used by both the average and the deviation (default 10; range 2..100000).</param>
    /// <param name="averagePeriod">Smoothing for the oscillator line (default 21; range 1..100000).</param>
    /// <param name="signalPeriod">Period of the simple average making the signal line (default 4; range 1..100000).</param>
    /// <returns>One value for each bar, in each output.</returns>
    public static (double[] WT1, double[] WT2) WaveTrend(this Prices prices, int channelPeriod = 10, int averagePeriod = 21, int signalPeriod = 4)
    {
        WaveTrendResult result = Checked(TAMath.WaveTrend(0, prices.Count - 1, prices.High, prices.Low, prices.Close, channelPeriod, averagePeriod, signalPeriod));
        return (result.Align(result.WT1), result.Align(result.WT2));
    }

    /// <summary>Weighted Close Price, for each bar. See <see cref="TAMath"/>.WclPrice.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] WclPrice(this Prices prices)
    {
        WclPriceResult result = Checked(TAMath.WclPrice(0, prices.Count - 1, prices.High, prices.Low, prices.Close));
        return result.Align(result.Real);
    }

    /// <summary>Williams %R, for each bar. See <see cref="TAMath"/>.WillR.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods for the calculation (default: 14).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] WillR(this Prices prices, int timePeriod = 14)
    {
        WillRResult result = Checked(TAMath.WillR(0, prices.Count - 1, prices.High, prices.Low, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>Weighted Moving Average, for each bar. See <see cref="TAMath"/>.Wma.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">The number of periods to use in the WMA calculation. Default is 30.</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Wma(this Prices prices, int timePeriod = 30)
    {
        WmaResult result = Checked(TAMath.Wma(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    /// <summary>ZigZag, for each bar. See <see cref="TAMath"/>.ZigZag.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="deviation">The minimum percentage deviation required to form a new ZigZag line (default: 5.0).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] ZigZag(this Prices prices, double deviation = 5.0)
    {
        ZigZagResult result = Checked(TAMath.ZigZag(0, prices.Count - 1, prices.High, prices.Low, deviation));
        return result.Align(result.Real);
    }

    /// <summary>Zero-Lag Exponential Moving Average, for each bar. See <see cref="TAMath"/>.Zlema.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="timePeriod">Number of bars in the exponential average; the de-lag distance derives from it (default 30; range 1..100000).</param>
    /// <returns>One value for each bar.</returns>
    public static double[] Zlema(this Prices prices, int timePeriod = 30)
    {
        ZlemaResult result = Checked(TAMath.Zlema(0, prices.Count - 1, prices.Close, timePeriod));
        return result.Align(result.Real);
    }

    private static double[] SameLength(double[] other, Prices prices)
        => other.Length == prices.Count ? other : throw new ArgumentException($"{other.Length} values for {prices.Count} bars.", nameof(other));

    private static T Checked<T>(T result)
        where T : IndicatorResult
        => result.RetCode == RetCode.Success ? result : throw new ArgumentException($"The calculation is not possible: {result.RetCode}.");
}
