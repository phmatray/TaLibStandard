// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

// Every function over a whole series, without the start and end indexes.
public static partial class TAMath
{
    /// <inheritdoc cref="Acos(int, int, double[])"/>
    public static AcosResult Acos(double[] real)
        => Acos(0, real.Length - 1, real);

    /// <inheritdoc cref="Ad(int, int, double[], double[], double[], double[])"/>
    public static AdResult Ad(double[] high, double[] low, double[] close, double[] volume)
        => Ad(0, high.Length - 1, high, low, close, volume);

    /// <inheritdoc cref="AdOsc(int, int, double[], double[], double[], double[], int, int)"/>
    public static AdOscResult AdOsc(double[] high, double[] low, double[] close, double[] volume, int fastPeriod = 3, int slowPeriod = 10)
        => AdOsc(0, high.Length - 1, high, low, close, volume, fastPeriod, slowPeriod);

    /// <inheritdoc cref="Add(int, int, double[], double[])"/>
    public static AddResult Add(double[] real0, double[] real1)
        => Add(0, real0.Length - 1, real0, real1);

    /// <inheritdoc cref="Adx(int, int, double[], double[], double[], int)"/>
    public static AdxResult Adx(double[] high, double[] low, double[] close, int timePeriod = 14)
        => Adx(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="Adxr(int, int, double[], double[], double[], int)"/>
    public static AdxrResult Adxr(double[] high, double[] low, double[] close, int timePeriod = 14)
        => Adxr(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="Apo(int, int, double[], int, int, MAType)"/>
    public static ApoResult Apo(double[] real, int fastPeriod = 12, int slowPeriod = 26, MAType maType = MAType.Sma)
        => Apo(0, real.Length - 1, real, fastPeriod, slowPeriod, maType);

    /// <inheritdoc cref="Aroon(int, int, double[], double[], int)"/>
    public static AroonResult Aroon(double[] high, double[] low, int timePeriod = 14)
        => Aroon(0, high.Length - 1, high, low, timePeriod);

    /// <inheritdoc cref="AroonOsc(int, int, double[], double[], int)"/>
    public static AroonOscResult AroonOsc(double[] high, double[] low, int timePeriod = 14)
        => AroonOsc(0, high.Length - 1, high, low, timePeriod);

    /// <inheritdoc cref="Asin(int, int, double[])"/>
    public static AsinResult Asin(double[] real)
        => Asin(0, real.Length - 1, real);

    /// <inheritdoc cref="Atan(int, int, double[])"/>
    public static AtanResult Atan(double[] real)
        => Atan(0, real.Length - 1, real);

    /// <inheritdoc cref="Atr(int, int, double[], double[], double[], int)"/>
    public static AtrResult Atr(double[] high, double[] low, double[] close, int timePeriod = 14)
        => Atr(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="AvgPrice(int, int, double[], double[], double[], double[])"/>
    public static AvgPriceResult AvgPrice(double[] open, double[] high, double[] low, double[] close)
        => AvgPrice(0, open.Length - 1, open, high, low, close);

    /// <inheritdoc cref="Beta(int, int, double[], double[], int)"/>
    public static BetaResult Beta(double[] real0, double[] real1, int timePeriod = 5)
        => Beta(0, real0.Length - 1, real0, real1, timePeriod);

    /// <inheritdoc cref="BollingerBands(int, int, double[], int, double, double, MAType)"/>
    public static BollingerBandsResult BollingerBands(double[] real, int timePeriod = 5, double nbDevUp = 2.0, double nbDevDn = 2.0, MAType maType = MAType.Sma)
        => BollingerBands(0, real.Length - 1, real, timePeriod, nbDevUp, nbDevDn, maType);

    /// <inheritdoc cref="Bop(int, int, double[], double[], double[], double[])"/>
    public static BopResult Bop(double[] open, double[] high, double[] low, double[] close)
        => Bop(0, open.Length - 1, open, high, low, close);

    /// <inheritdoc cref="Cci(int, int, double[], double[], double[], int)"/>
    public static CciResult Cci(double[] high, double[] low, double[] close, int timePeriod = 14)
        => Cci(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="Ceil(int, int, double[])"/>
    public static CeilResult Ceil(double[] real)
        => Ceil(0, real.Length - 1, real);

    /// <inheritdoc cref="Cmo(int, int, double[], int)"/>
    public static CmoResult Cmo(double[] real, int timePeriod = 14)
        => Cmo(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Correl(int, int, double[], double[], int)"/>
    public static CorrelResult Correl(double[] real0, double[] real1, int timePeriod = 30)
        => Correl(0, real0.Length - 1, real0, real1, timePeriod);

    /// <inheritdoc cref="Cos(int, int, double[])"/>
    public static CosResult Cos(double[] real)
        => Cos(0, real.Length - 1, real);

    /// <inheritdoc cref="Cosh(int, int, double[])"/>
    public static CoshResult Cosh(double[] real)
        => Cosh(0, real.Length - 1, real);

    /// <inheritdoc cref="Dema(int, int, double[], int)"/>
    public static DemaResult Dema(double[] real, int timePeriod = 30)
        => Dema(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Div(int, int, double[], double[])"/>
    public static DivResult Div(double[] real0, double[] real1)
        => Div(0, real0.Length - 1, real0, real1);

    /// <inheritdoc cref="Dx(int, int, double[], double[], double[], int)"/>
    public static DxResult Dx(double[] high, double[] low, double[] close, int timePeriod)
        => Dx(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="Dx(int, int, double[], double[], double[])"/>
    public static DxResult Dx(double[] high, double[] low, double[] close)
        => Dx(0, high.Length - 1, high, low, close);

    /// <inheritdoc cref="Ema(int, int, double[], int)"/>
    public static EmaResult Ema(double[] real, int timePeriod = 30)
        => Ema(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Exp(int, int, double[])"/>
    public static ExpResult Exp(double[] real)
        => Exp(0, real.Length - 1, real);

    /// <inheritdoc cref="Floor(int, int, double[])"/>
    public static FloorResult Floor(double[] real)
        => Floor(0, real.Length - 1, real);

    /// <inheritdoc cref="HtDcPeriod(int, int, double[])"/>
    public static HtDcPeriodResult HtDcPeriod(double[] real)
        => HtDcPeriod(0, real.Length - 1, real);

    /// <inheritdoc cref="HtDcPhase(int, int, double[])"/>
    public static HtDcPhaseResult HtDcPhase(double[] real)
        => HtDcPhase(0, real.Length - 1, real);

    /// <inheritdoc cref="HtPhasor(int, int, double[])"/>
    public static HtPhasorResult HtPhasor(double[] real)
        => HtPhasor(0, real.Length - 1, real);

    /// <inheritdoc cref="HtSine(int, int, double[])"/>
    public static HtSineResult HtSine(double[] real)
        => HtSine(0, real.Length - 1, real);

    /// <inheritdoc cref="HtTrendMode(int, int, double[])"/>
    public static HtTrendModeResult HtTrendMode(double[] real)
        => HtTrendMode(0, real.Length - 1, real);

    /// <inheritdoc cref="HtTrendline(int, int, double[])"/>
    public static HtTrendlineResult HtTrendline(double[] real)
        => HtTrendline(0, real.Length - 1, real);

    /// <inheritdoc cref="Kama(int, int, double[], int)"/>
    public static KamaResult Kama(double[] real, int timePeriod = 30)
        => Kama(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="LinearReg(int, int, double[], int)"/>
    public static LinearRegResult LinearReg(double[] real, int timePeriod = 14)
        => LinearReg(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="LinearRegAngle(int, int, double[], int)"/>
    public static LinearRegAngleResult LinearRegAngle(double[] real, int timePeriod = 14)
        => LinearRegAngle(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="LinearRegIntercept(int, int, double[], int)"/>
    public static LinearRegInterceptResult LinearRegIntercept(double[] real, int timePeriod = 14)
        => LinearRegIntercept(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="LinearRegSlope(int, int, double[], int)"/>
    public static LinearRegSlopeResult LinearRegSlope(double[] real, int timePeriod = 14)
        => LinearRegSlope(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Ln(int, int, double[])"/>
    public static LnResult Ln(double[] real)
        => Ln(0, real.Length - 1, real);

    /// <inheritdoc cref="Log10(int, int, double[])"/>
    public static Log10Result Log10(double[] real)
        => Log10(0, real.Length - 1, real);

    /// <inheritdoc cref="Macd(int, int, double[], int, int, int)"/>
    public static MacdResult Macd(double[] real, int optInFastPeriod = 12, int optInSlowPeriod = 26, int optInSignalPeriod = 9)
        => Macd(0, real.Length - 1, real, optInFastPeriod, optInSlowPeriod, optInSignalPeriod);

    /// <inheritdoc cref="MacdExt(int, int, double[], int, MAType, int, MAType, int, MAType)"/>
    public static MacdExtResult MacdExt(double[] real, int fastPeriod = 12, MAType fastMAType = MAType.Sma, int slowPeriod = 26, MAType slowMAType = MAType.Sma, int signalPeriod = 9, MAType signalMAType = MAType.Sma)
        => MacdExt(0, real.Length - 1, real, fastPeriod, fastMAType, slowPeriod, slowMAType, signalPeriod, signalMAType);

    /// <inheritdoc cref="MacdFix(int, int, double[], int)"/>
    public static MacdFixResult MacdFix(double[] real, int signalPeriod = 9)
        => MacdFix(0, real.Length - 1, real, signalPeriod);

    /// <inheritdoc cref="Mama(int, int, double[], double, double)"/>
    public static MamaResult Mama(double[] real, double fastLimit, double slowLimit)
        => Mama(0, real.Length - 1, real, fastLimit, slowLimit);

    /// <inheritdoc cref="Mama(int, int, double[])"/>
    public static MamaResult Mama(double[] real)
        => Mama(0, real.Length - 1, real);

    /// <inheritdoc cref="Max(int, int, double[], int)"/>
    public static MaxResult Max(double[] real, int timePeriod = 30)
        => Max(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MaxIndex(int, int, double[], int)"/>
    public static MaxIndexResult MaxIndex(double[] real, int timePeriod = 30)
        => MaxIndex(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MedPrice(int, int, double[], double[])"/>
    public static MedPriceResult MedPrice(double[] high, double[] low)
        => MedPrice(0, high.Length - 1, high, low);

    /// <inheritdoc cref="Mfi(int, int, double[], double[], double[], double[], int)"/>
    public static MfiResult Mfi(double[] high, double[] low, double[] close, double[] volume, int timePeriod = 14)
        => Mfi(0, high.Length - 1, high, low, close, volume, timePeriod);

    /// <inheritdoc cref="MidPoint(int, int, double[], int)"/>
    public static MidPointResult MidPoint(double[] real, int timePeriod = 14)
        => MidPoint(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MidPrice(int, int, double[], double[], int)"/>
    public static MidPriceResult MidPrice(double[] high, double[] low, int timePeriod = 14)
        => MidPrice(0, high.Length - 1, high, low, timePeriod);

    /// <inheritdoc cref="Min(int, int, double[], int)"/>
    public static MinResult Min(double[] real, int timePeriod = 30)
        => Min(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MinIndex(int, int, double[], int)"/>
    public static MinIndexResult MinIndex(double[] real, int timePeriod = 30)
        => MinIndex(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MinMax(int, int, double[], int)"/>
    public static MinMaxResult MinMax(double[] real, int timePeriod = 30)
        => MinMax(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MinMaxIndex(int, int, double[], int)"/>
    public static MinMaxIndexResult MinMaxIndex(double[] real, int timePeriod)
        => MinMaxIndex(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MinMaxIndex(int, int, double[])"/>
    public static MinMaxIndexResult MinMaxIndex(double[] real)
        => MinMaxIndex(0, real.Length - 1, real);

    /// <inheritdoc cref="MinusDI(int, int, double[], double[], double[], int)"/>
    public static MinusDIResult MinusDI(double[] high, double[] low, double[] close, int timePeriod)
        => MinusDI(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="MinusDI(int, int, double[], double[], double[])"/>
    public static MinusDIResult MinusDI(double[] high, double[] low, double[] close)
        => MinusDI(0, high.Length - 1, high, low, close);

    /// <inheritdoc cref="MinusDM(int, int, double[], double[], int)"/>
    public static MinusDMResult MinusDM(double[] high, double[] low, int timePeriod = 14)
        => MinusDM(0, high.Length - 1, high, low, timePeriod);

    /// <inheritdoc cref="Mom(int, int, double[], int)"/>
    public static MomResult Mom(double[] real, int timePeriod = 10)
        => Mom(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="MovingAverage(int, int, double[], int, MAType)"/>
    public static MovingAverageResult MovingAverage(double[] real, int timePeriod = 30, MAType maType = MAType.Sma)
        => MovingAverage(0, real.Length - 1, real, timePeriod, maType);

    /// <inheritdoc cref="MovingAverageVariablePeriod(int, int, double[], double[], int, int, MAType)"/>
    public static MovingAverageVariablePeriodResult MovingAverageVariablePeriod(double[] real, double[] periods, int minPeriod, int maxPeriod, MAType maType)
        => MovingAverageVariablePeriod(0, real.Length - 1, real, periods, minPeriod, maxPeriod, maType);

    /// <inheritdoc cref="MovingAverageVariablePeriod(int, int, double[], double[])"/>
    public static MovingAverageVariablePeriodResult MovingAverageVariablePeriod(double[] real, double[] periods)
        => MovingAverageVariablePeriod(0, real.Length - 1, real, periods);

    /// <inheritdoc cref="Mult(int, int, double[], double[])"/>
    public static MultResult Mult(double[] real0, double[] real1)
        => Mult(0, real0.Length - 1, real0, real1);

    /// <inheritdoc cref="Natr(int, int, double[], double[], double[], int)"/>
    public static NatrResult Natr(double[] high, double[] low, double[] close, int timePeriod = 14)
        => Natr(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="Obv(int, int, double[], double[])"/>
    public static ObvResult Obv(double[] real, double[] volume)
        => Obv(0, real.Length - 1, real, volume);

    /// <inheritdoc cref="PlusDI(int, int, double[], double[], double[], int)"/>
    public static PlusDIResult PlusDI(double[] high, double[] low, double[] close, int timePeriod)
        => PlusDI(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="PlusDI(int, int, double[], double[], double[])"/>
    public static PlusDIResult PlusDI(double[] high, double[] low, double[] close)
        => PlusDI(0, high.Length - 1, high, low, close);

    /// <inheritdoc cref="PlusDM(int, int, double[], double[], int)"/>
    public static PlusDMResult PlusDM(double[] high, double[] low, int timePeriod = 14)
        => PlusDM(0, high.Length - 1, high, low, timePeriod);

    /// <inheritdoc cref="Ppo(int, int, double[], int, int, MAType)"/>
    public static PpoResult Ppo(double[] real, int fastPeriod = 12, int slowPeriod = 26, MAType maType = MAType.Sma)
        => Ppo(0, real.Length - 1, real, fastPeriod, slowPeriod, maType);

    /// <inheritdoc cref="Roc(int, int, double[], int)"/>
    public static RocResult Roc(double[] real, int timePeriod = 10)
        => Roc(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="RocP(int, int, double[], int)"/>
    public static RocPResult RocP(double[] real, int timePeriod = 10)
        => RocP(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="RocR(int, int, double[], int)"/>
    public static RocRResult RocR(double[] real, int timePeriod = 10)
        => RocR(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="RocR100(int, int, double[], int)"/>
    public static RocR100Result RocR100(double[] real, int timePeriod = 10)
        => RocR100(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Rsi(int, int, double[], int)"/>
    public static RsiResult Rsi(double[] real, int timePeriod = 14)
        => Rsi(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Sar(int, int, double[], double[], double, double)"/>
    public static SarResult Sar(double[] high, double[] low, double acceleration = 0.02, double maximum = 0.2)
        => Sar(0, high.Length - 1, high, low, acceleration, maximum);

    /// <inheritdoc cref="SarExt(int, int, double[], double[], double, double, double, double, double, double, double, double)"/>
    public static SarExtResult SarExt(double[] high, double[] low, double startValue = 0.0, double offsetOnReverse = 0.0, double accelerationInitLong = 0.02, double accelerationLong = 0.02, double accelerationMaxLong = 0.2, double accelerationInitShort = 0.02, double accelerationShort = 0.02, double accelerationMaxShort = 0.2)
        => SarExt(0, high.Length - 1, high, low, startValue, offsetOnReverse, accelerationInitLong, accelerationLong, accelerationMaxLong, accelerationInitShort, accelerationShort, accelerationMaxShort);

    /// <inheritdoc cref="Sin(int, int, double[])"/>
    public static SinResult Sin(double[] real)
        => Sin(0, real.Length - 1, real);

    /// <inheritdoc cref="Sinh(int, int, double[])"/>
    public static SinhResult Sinh(double[] real)
        => Sinh(0, real.Length - 1, real);

    /// <inheritdoc cref="Sma(int, int, double[], int)"/>
    public static SmaResult Sma(double[] real, int timePeriod = 30)
        => Sma(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Sqrt(int, int, double[])"/>
    public static SqrtResult Sqrt(double[] real)
        => Sqrt(0, real.Length - 1, real);

    /// <inheritdoc cref="StdDev(int, int, double[], int, double)"/>
    public static StdDevResult StdDev(double[] real, int timePeriod = 5, double nbDev = 1.0)
        => StdDev(0, real.Length - 1, real, timePeriod, nbDev);

    /// <inheritdoc cref="Stoch(int, int, double[], double[], double[], int, int, MAType, int, MAType)"/>
    public static StochResult Stoch(double[] high, double[] low, double[] close, int fastKPeriod = 5, int slowKPeriod = 3, MAType slowKMAType = MAType.Sma, int slowDPeriod = 3, MAType slowDMAType = MAType.Sma)
        => Stoch(0, high.Length - 1, high, low, close, fastKPeriod, slowKPeriod, slowKMAType, slowDPeriod, slowDMAType);

    /// <inheritdoc cref="StochF(int, int, double[], double[], double[], int, int, MAType)"/>
    public static StochFResult StochF(double[] high, double[] low, double[] close, int fastKPeriod = 5, int fastDPeriod = 3, MAType fastDMAType = MAType.Sma)
        => StochF(0, high.Length - 1, high, low, close, fastKPeriod, fastDPeriod, fastDMAType);

    /// <inheritdoc cref="StochRsi(int, int, double[], int, int, int, MAType)"/>
    public static StochRsiResult StochRsi(double[] real, int timePeriod = 14, int fastKPeriod = 5, int fastDPeriod = 3, MAType fastDMAType = MAType.Sma)
        => StochRsi(0, real.Length - 1, real, timePeriod, fastKPeriod, fastDPeriod, fastDMAType);

    /// <inheritdoc cref="Sub(int, int, double[], double[])"/>
    public static SubResult Sub(double[] real0, double[] real1)
        => Sub(0, real0.Length - 1, real0, real1);

    /// <inheritdoc cref="Sum(int, int, double[], int)"/>
    public static SumResult Sum(double[] real, int timePeriod = 30)
        => Sum(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="T3(int, int, double[], int, double)"/>
    public static T3Result T3(double[] real, int timePeriod = 5, double vFactor = 0.7)
        => T3(0, real.Length - 1, real, timePeriod, vFactor);

    /// <inheritdoc cref="Tan(int, int, double[])"/>
    public static TanResult Tan(double[] real)
        => Tan(0, real.Length - 1, real);

    /// <inheritdoc cref="Tanh(int, int, double[])"/>
    public static TanhResult Tanh(double[] real)
        => Tanh(0, real.Length - 1, real);

    /// <inheritdoc cref="Tema(int, int, double[], int)"/>
    public static TemaResult Tema(double[] real, int timePeriod = 30)
        => Tema(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Trima(int, int, double[], int)"/>
    public static TrimaResult Trima(double[] real, int timePeriod = 30)
        => Trima(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="Trix(int, int, double[], int)"/>
    public static TrixResult Trix(double[] real, int timePeriod = 30)
        => Trix(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="TrueRange(int, int, double[], double[], double[])"/>
    public static TrueRangeResult TrueRange(double[] high, double[] low, double[] close)
        => TrueRange(0, high.Length - 1, high, low, close);

    /// <inheritdoc cref="Tsf(int, int, double[], int)"/>
    public static TsfResult Tsf(double[] real, int timePeriod = 14)
        => Tsf(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="TypPrice(int, int, double[], double[], double[])"/>
    public static TypPriceResult TypPrice(double[] high, double[] low, double[] close)
        => TypPrice(0, high.Length - 1, high, low, close);

    /// <inheritdoc cref="UltOsc(int, int, double[], double[], double[], int, int, int)"/>
    public static UltOscResult UltOsc(double[] high, double[] low, double[] close, int timePeriod1 = 7, int timePeriod2 = 14, int timePeriod3 = 28)
        => UltOsc(0, high.Length - 1, high, low, close, timePeriod1, timePeriod2, timePeriod3);

    /// <inheritdoc cref="Variance(int, int, double[], int, double)"/>
    public static VarianceResult Variance(double[] real, int timePeriod = 5, double nbDev = 1.0)
        => Variance(0, real.Length - 1, real, timePeriod, nbDev);

    /// <inheritdoc cref="WclPrice(int, int, double[], double[], double[])"/>
    public static WclPriceResult WclPrice(double[] high, double[] low, double[] close)
        => WclPrice(0, high.Length - 1, high, low, close);

    /// <inheritdoc cref="WillR(int, int, double[], double[], double[], int)"/>
    public static WillRResult WillR(double[] high, double[] low, double[] close, int timePeriod = 14)
        => WillR(0, high.Length - 1, high, low, close, timePeriod);

    /// <inheritdoc cref="Wma(int, int, double[], int)"/>
    public static WmaResult Wma(double[] real, int timePeriod = 30)
        => Wma(0, real.Length - 1, real, timePeriod);

    /// <inheritdoc cref="ZigZag(int, int, double[], double[], double)"/>
    public static ZigZagResult ZigZag(double[] high, double[] low, double deviation = 5.0)
        => ZigZag(0, high.Length - 1, high, low, deviation);
}
