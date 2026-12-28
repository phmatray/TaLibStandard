// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>
/// Indicators for bars that arrive one at a time. Each new bar costs the same, however many came before.
/// </summary>
/// <remarks>
/// <para>The values are those of <see cref="TAMath"/> on the whole series, with its default settings: no unstable period, and
/// <c>Compatibility.Default</c>.</para>
/// <para>To start from a history, give its bars to <see cref="LiveIndicator{TInput, TOutput}.Update"/> first.</para>
/// </remarks>
public static class Live
{
    /// <summary>Simple moving average. See <see cref="TAMath"/>.Sma.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Sma(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<SmaState, double, double>(new SmaState(timePeriod));
    }

    /// <summary>Exponential moving average. See <see cref="TAMath"/>.Ema.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Ema(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<EmaState, double, double>(new EmaState(timePeriod));
    }

    /// <summary>Double exponential moving average. See <see cref="TAMath"/>.Dema.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Dema(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<DemaState, double, double>(new DemaState(timePeriod));
    }

    /// <summary>Triple exponential moving average. See <see cref="TAMath"/>.Tema.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Tema(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<TemaState, double, double>(new TemaState(timePeriod));
    }

    /// <summary>Weighted moving average. See <see cref="TAMath"/>.Wma.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Wma(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<WmaState, double, double>(new WmaState(timePeriod));
    }

    /// <summary>Highest value over a window. See <see cref="TAMath"/>.Max.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Max(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<ExtremeState, double, double>(new ExtremeState(timePeriod, false));
    }

    /// <summary>Lowest value over a window. See <see cref="TAMath"/>.Min.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Min(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<ExtremeState, double, double>(new ExtremeState(timePeriod, true));
    }

    /// <summary>Momentum. See <see cref="TAMath"/>.Mom.</summary>
    /// <param name="timePeriod">The number of bars to look back (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Mom(int timePeriod = 10)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<MomState, double, double>(new MomState(timePeriod, false));
    }

    /// <summary>Rate of change, in percent. See <see cref="TAMath"/>.Roc.</summary>
    /// <param name="timePeriod">The number of bars to look back (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Roc(int timePeriod = 10)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<MomState, double, double>(new MomState(timePeriod, true));
    }

    /// <summary>Standard deviation. See <see cref="TAMath"/>.StdDev.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="nbDev">The factor of the deviation.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> StdDev(int timePeriod = 5, double nbDev = 1.0)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<StdDevState, double, double>(new StdDevState(timePeriod, nbDev));
    }

    /// <summary>Relative strength index. See <see cref="TAMath"/>.Rsi.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, double> Rsi(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<RsiState, double, double>(new RsiState(timePeriod));
    }

    /// <summary>Moving average convergence/divergence. See <see cref="TAMath"/>.Macd.</summary>
    /// <param name="fastPeriod">The number of bars of the fast average (from 2 to 100000).</param>
    /// <param name="slowPeriod">The number of bars of the slow average (from 2 to 100000).</param>
    /// <param name="signalPeriod">The number of bars of the signal (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, (double Macd, double Signal, double Histogram)> Macd(int fastPeriod = 12, int slowPeriod = 26, int signalPeriod = 9)
    {
        Check(fastPeriod, 2, nameof(fastPeriod));
        Check(slowPeriod, 2, nameof(slowPeriod));
        Check(signalPeriod, 1, nameof(signalPeriod));
        return new LiveIndicator<MacdState, double, (double Macd, double Signal, double Histogram)>(new MacdState(Math.Min(fastPeriod, slowPeriod), Math.Max(fastPeriod, slowPeriod), signalPeriod));
    }

    /// <summary>Bollinger bands, around a simple moving average. See <see cref="TAMath"/>.BollingerBands.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="nbDevUp">The number of deviations up to the upper band.</param>
    /// <param name="nbDevDn">The number of deviations down to the lower band.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, (double Upper, double Middle, double Lower)> BollingerBands(int timePeriod = 5, double nbDevUp = 2.0, double nbDevDn = 2.0)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<BollingerBandsState, double, (double Upper, double Middle, double Lower)>(new BollingerBandsState(timePeriod, nbDevUp, nbDevDn));
    }

    /// <summary>Stochastic of the relative strength index. See <see cref="TAMath"/>.StochRsi.</summary>
    /// <param name="timePeriod">The number of bars of the relative strength index (from 2 to 100000).</param>
    /// <param name="fastKPeriod">The number of bars of %K (from 1 to 100000).</param>
    /// <param name="fastDPeriod">The number of bars that smooth %D (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<double, (double K, double D)> StochRsi(int timePeriod = 14, int fastKPeriod = 5, int fastDPeriod = 3)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        Check(fastKPeriod, 1, nameof(fastKPeriod));
        Check(fastDPeriod, 1, nameof(fastDPeriod));
        return new LiveIndicator<StochRsiState, double, (double K, double D)>(new StochRsiState(timePeriod, fastKPeriod, fastDPeriod));
    }

    /// <summary>True range. See <see cref="TAMath"/>.TrueRange.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> TrueRange()
    {
        return new LiveIndicator<AverageRangeState, LiveBar, double>(new AverageRangeState(1, 1.0, 0.0));
    }

    /// <summary>Average true range. See <see cref="TAMath"/>.Atr.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Atr(int timePeriod = 14)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<AverageRangeState, LiveBar, double>(AverageRangeState.Wilder(timePeriod));
    }

    /// <summary>Average true range, in percent of the price. See <see cref="TAMath"/>.Natr.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Natr(int timePeriod = 14)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<NatrState, LiveBar, double>(new NatrState(timePeriod));
    }

    /// <summary>Plus directional indicator. See <see cref="TAMath"/>.PlusDI.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> PlusDI(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<DirectionalState, LiveBar, double>(new DirectionalState(timePeriod, DirectionalOutput.PlusDI));
    }

    /// <summary>Minus directional indicator. See <see cref="TAMath"/>.MinusDI.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> MinusDI(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<DirectionalState, LiveBar, double>(new DirectionalState(timePeriod, DirectionalOutput.MinusDI));
    }

    /// <summary>Directional movement index. See <see cref="TAMath"/>.Dx.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Dx(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<DirectionalState, LiveBar, double>(new DirectionalState(timePeriod, DirectionalOutput.Dx));
    }

    /// <summary>Average directional movement index. See <see cref="TAMath"/>.Adx.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Adx(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<DirectionalState, LiveBar, double>(new DirectionalState(timePeriod, DirectionalOutput.Adx));
    }

    /// <summary>Slow stochastic. See <see cref="TAMath"/>.Stoch.</summary>
    /// <param name="fastKPeriod">The number of bars of the raw %K (from 1 to 100000).</param>
    /// <param name="slowKPeriod">The number of bars that smooth %K (from 1 to 100000).</param>
    /// <param name="slowDPeriod">The number of bars that smooth %D (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double K, double D)> Stoch(int fastKPeriod = 5, int slowKPeriod = 3, int slowDPeriod = 3)
    {
        Check(fastKPeriod, 1, nameof(fastKPeriod));
        Check(slowKPeriod, 1, nameof(slowKPeriod));
        Check(slowDPeriod, 1, nameof(slowDPeriod));
        return new LiveIndicator<StochState, LiveBar, (double K, double D)>(new StochState(fastKPeriod, slowKPeriod, slowDPeriod));
    }

    /// <summary>Fast stochastic. See <see cref="TAMath"/>.StochF.</summary>
    /// <param name="fastKPeriod">The number of bars of %K (from 1 to 100000).</param>
    /// <param name="fastDPeriod">The number of bars that smooth %D (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double K, double D)> StochF(int fastKPeriod = 5, int fastDPeriod = 3)
    {
        Check(fastKPeriod, 1, nameof(fastKPeriod));
        Check(fastDPeriod, 1, nameof(fastDPeriod));
        return new LiveIndicator<StochFState, LiveBar, (double K, double D)>(new StochFState(fastKPeriod, fastDPeriod));
    }

    /// <summary>Williams' %R. See <see cref="TAMath"/>.WillR.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> WillR(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<WillRState, LiveBar, double>(new WillRState(timePeriod));
    }

    /// <summary>Commodity channel index. See <see cref="TAMath"/>.Cci.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Cci(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<CciState, LiveBar, double>(new CciState(timePeriod));
    }

    /// <summary>Money flow index. See <see cref="TAMath"/>.Mfi.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Mfi(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<MfiState, LiveBar, double>(new MfiState(timePeriod));
    }

    /// <summary>On balance volume. See <see cref="TAMath"/>.Obv.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Obv()
    {
        return new LiveIndicator<ObvState, LiveBar, double>(default);
    }

    /// <summary>Accumulation/distribution line. See <see cref="TAMath"/>.Ad.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Ad()
    {
        return new LiveIndicator<AdState, LiveBar, double>(default);
    }

    /// <summary>Volume weighted average price, from the first bar. See <see cref="TAMath"/>.Vwap.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Vwap()
    {
        return new LiveIndicator<VwapState, LiveBar, double>(default);
    }

    /// <summary>Donchian channels. See <see cref="TAMath"/>.Donchian.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Upper, double Middle, double Lower)> Donchian(int timePeriod = 20)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<DonchianState, LiveBar, (double Upper, double Middle, double Lower)>(new DonchianState(timePeriod));
    }

    /// <summary>Keltner channels. See <see cref="TAMath"/>.Kc.</summary>
    /// <param name="timePeriod">The number of bars of the average (from 2 to 100000).</param>
    /// <param name="atrPeriod">The number of bars of the average true range (from 1 to 100000).</param>
    /// <param name="nbDev">The number of average ranges between the average and a band.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Upper, double Middle, double Lower)> Kc(int timePeriod = 20, int atrPeriod = 10, double nbDev = 2.0)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        Check(atrPeriod, 1, nameof(atrPeriod));
        return new LiveIndicator<KcState, LiveBar, (double Upper, double Middle, double Lower)>(new KcState(timePeriod, atrPeriod, nbDev));
    }

    /// <summary>Supertrend: the line, and 1 above it or -1 below. See <see cref="TAMath"/>.Supertrend.</summary>
    /// <param name="timePeriod">The number of bars of the average true range (from 2 to 100000).</param>
    /// <param name="multiplier">The number of average ranges between the price and the line.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A number of bars is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Value, int Trend)> Supertrend(int timePeriod = 10, double multiplier = 3.0)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<SupertrendState, LiveBar, (double Value, int Trend)>(new SupertrendState(timePeriod, multiplier));
    }

    /// <summary>Wilder moving average. See <see cref="TAMath"/>.Rma.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Rma(int timePeriod = 30)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<RmaState, double, double>(new RmaState(timePeriod));
    }

    /// <summary>Kaufman adaptive moving average. See <see cref="TAMath"/>.Kama.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Kama(int timePeriod = 30)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<KamaState, double, double>(new KamaState(timePeriod));
    }

    /// <summary>Triple exponential moving average of Tillson. See <see cref="TAMath"/>.T3.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="vFactor">How much of the overshoot to keep, from 0 to 1.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> T3(int timePeriod = 5, double vFactor = 0.7)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        ArgumentOutOfRangeException.ThrowIfNegative(vFactor);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(vFactor, 1.0);
        return new LiveIndicator<T3State, double, double>(new T3State(timePeriod, vFactor));
    }

    /// <summary>Change of a triple exponential average, in percent. See <see cref="TAMath"/>.Trix.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Trix(int timePeriod = 30)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<TrixState, double, double>(new TrixState(timePeriod));
    }

    /// <summary>Exponential moving average with its lag removed. See <see cref="TAMath"/>.Zlema.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Zlema(int timePeriod = 30)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<ZlemaState, double, double>(new ZlemaState(timePeriod));
    }

    /// <summary>Exponential moving average that follows the momentum. See <see cref="TAMath"/>.Vidya.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <param name="cmoPeriod">The number of bars of the momentum (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Vidya(int timePeriod = 12, int cmoPeriod = 9)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        Check(cmoPeriod, 2, nameof(cmoPeriod));
        return new LiveIndicator<VidyaState, double, double>(new VidyaState(timePeriod, cmoPeriod));
    }

    /// <summary>McGinley dynamic. See <see cref="TAMath"/>.Mcgd.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Mcgd(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<McgdState, double, double>(new McgdState(timePeriod));
    }

    /// <summary>Super smoother of Ehlers. See <see cref="TAMath"/>.Ssf.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 10000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Ssf(int timePeriod = 10)
    {
        Check(timePeriod, 1, nameof(timePeriod), 10000);
        return new LiveIndicator<FilterState, double, double>(FilterState.SuperSmoother(timePeriod));
    }

    /// <summary>Gaussian filter of Ehlers, two poles. See <see cref="TAMath"/>.SwakGauss.</summary>
    /// <param name="timePeriod">The number of bars of the shortest cycle kept (from 2 to 10000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> SwakGauss(int timePeriod = 20)
    {
        Check(timePeriod, 2, nameof(timePeriod), 10000);
        return new LiveIndicator<FilterState, double, double>(FilterState.Gauss(timePeriod));
    }

    /// <summary>Butterworth filter of Ehlers, two poles. See <see cref="TAMath"/>.SwakButter.</summary>
    /// <param name="timePeriod">The number of bars of the shortest cycle kept (from 2 to 10000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> SwakButter(int timePeriod = 20)
    {
        Check(timePeriod, 2, nameof(timePeriod), 10000);
        return new LiveIndicator<FilterState, double, double>(FilterState.Butterworth(timePeriod));
    }

    /// <summary>High-pass filter of Ehlers, one pole. See <see cref="TAMath"/>.SwakHp.</summary>
    /// <param name="timePeriod">The number of bars of the longest cycle kept (from 5 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> SwakHp(int timePeriod = 20)
    {
        Check(timePeriod, 5, nameof(timePeriod));
        return new LiveIndicator<FilterState, double, double>(FilterState.HighPass(timePeriod));
    }

    /// <summary>High-pass filter of Ehlers, two poles. See <see cref="TAMath"/>.Swak2Php.</summary>
    /// <param name="timePeriod">The number of bars of the longest cycle kept (from 2 to 10000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Swak2Php(int timePeriod = 20)
    {
        Check(timePeriod, 2, nameof(timePeriod), 10000);
        return new LiveIndicator<FilterState, double, double>(FilterState.HighPass2(timePeriod));
    }

    /// <summary>Band-pass filter of Ehlers. See <see cref="TAMath"/>.SwakBp.</summary>
    /// <param name="timePeriod">The number of bars of the cycle (from 5 to 2000).</param>
    /// <param name="delta">Half the width of the band, as a part of its center.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> SwakBp(int timePeriod = 20, double delta = 0.1)
    {
        Check(timePeriod, 5, nameof(timePeriod), 2000);
        return new LiveIndicator<FilterState, double, double>(FilterState.BandPass(timePeriod, delta));
    }

    /// <summary>Chande momentum oscillator, smoothed as Wilder does. See <see cref="TAMath"/>.Cmo.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Cmo(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<CmoState, double, double>(new CmoState(timePeriod));
    }

    /// <summary>True strength index. See <see cref="TAMath"/>.Tsi.</summary>
    /// <param name="firstPeriod">The number of bars of the first average (from 2 to 100000).</param>
    /// <param name="secondPeriod">The number of bars of the second average (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Tsi(int firstPeriod = 25, int secondPeriod = 13)
    {
        Check(firstPeriod, 2, nameof(firstPeriod));
        Check(secondPeriod, 2, nameof(secondPeriod));
        return new LiveIndicator<TsiState, double, double>(new TsiState(firstPeriod, secondPeriod));
    }

    /// <summary>Relative volatility index. See <see cref="TAMath"/>.Rvi.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <param name="stdDevPeriod">The number of bars of the standard deviation (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Rvi(int timePeriod = 14, int stdDevPeriod = 10)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        Check(stdDevPeriod, 2, nameof(stdDevPeriod));
        return new LiveIndicator<RviState, double, double>(new RviState(timePeriod, stdDevPeriod));
    }

    /// <summary>Relative strength index of Connors. See <see cref="TAMath"/>.Crsi.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="streakPeriod">The number of bars of the index of the streaks (from 2 to 100000).</param>
    /// <param name="rankPeriod">The number of changes among which the last one is ranked (from 2 to 10000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Crsi(int timePeriod = 3, int streakPeriod = 2, int rankPeriod = 100)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        Check(streakPeriod, 2, nameof(streakPeriod));
        Check(rankPeriod, 2, nameof(rankPeriod), 10000);
        return new LiveIndicator<CrsiState, double, double>(new CrsiState(timePeriod, streakPeriod, rankPeriod));
    }

    /// <summary>Derivative oscillator. See <see cref="TAMath"/>.Dosc.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="firstPeriod">The number of bars of the first average (from 2 to 100000).</param>
    /// <param name="secondPeriod">The number of bars of the second average (from 2 to 100000).</param>
    /// <param name="signalPeriod">The number of bars of the signal (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Dosc(int timePeriod = 14, int firstPeriod = 5, int secondPeriod = 3, int signalPeriod = 9)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        Check(firstPeriod, 2, nameof(firstPeriod));
        Check(secondPeriod, 2, nameof(secondPeriod));
        Check(signalPeriod, 2, nameof(signalPeriod));
        return new LiveIndicator<DoscState, double, double>(new DoscState(timePeriod, firstPeriod, secondPeriod, signalPeriod));
    }

    /// <summary>Schaff trend cycle. See <see cref="TAMath"/>.Stc.</summary>
    /// <param name="fastPeriod">The number of bars of the fast average (from 2 to 100000).</param>
    /// <param name="slowPeriod">The number of bars of the slow average (from 2 to 100000).</param>
    /// <param name="cyclePeriod">The number of bars of the cycle (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, double> Stc(int fastPeriod = 23, int slowPeriod = 50, int cyclePeriod = 10)
    {
        Check(fastPeriod, 2, nameof(fastPeriod));
        Check(slowPeriod, 2, nameof(slowPeriod));
        Check(cyclePeriod, 2, nameof(cyclePeriod));
        return new LiveIndicator<StcState, double, double>(new StcState(Math.Min(fastPeriod, slowPeriod), Math.Max(fastPeriod, slowPeriod), cyclePeriod));
    }

    /// <summary>Sum of every price since the first one. See <see cref="TAMath"/>.CumSum.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<double, double> CumSum()
        => new LiveIndicator<CumSumState, double, double>(new CumSumState());

    /// <summary>Moving average convergence divergence, 12 and 26 bars with their historical factors. See <see cref="TAMath"/>.MacdFix.</summary>
    /// <param name="signalPeriod">The number of bars of the signal (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, (double Macd, double Signal, double Histogram)> MacdFix(int signalPeriod = 9)
    {
        Check(signalPeriod, 1, nameof(signalPeriod));
        return new LiveIndicator<MacdState, double, (double Macd, double Signal, double Histogram)>(new MacdState(12, 0.15, 26, 0.075, signalPeriod));
    }

    /// <summary>Heikin-Ashi candles. See <see cref="TAMath"/>.Ha.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, (double Open, double High, double Low, double Close)> Ha()
        => new LiveIndicator<HaState, LiveBar, (double Open, double High, double Low, double Close)>(new HaState());

    /// <summary>Upward directional movement. See <see cref="TAMath"/>.PlusDM.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> PlusDM(int timePeriod = 14)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<DirectionalMoveState, LiveBar, double>(new DirectionalMoveState(timePeriod, false));
    }

    /// <summary>Downward directional movement. See <see cref="TAMath"/>.MinusDM.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> MinusDM(int timePeriod = 14)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<DirectionalMoveState, LiveBar, double>(new DirectionalMoveState(timePeriod, true));
    }

    /// <summary>Average directional index, averaged with its value some bars ago. See <see cref="TAMath"/>.Adxr.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Adxr(int timePeriod = 14)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<AdxrState, LiveBar, double>(new AdxrState(timePeriod));
    }

    /// <summary>Parabolic stop and reverse. See <see cref="TAMath"/>.Sar.</summary>
    /// <param name="acceleration">The step of the acceleration, 0 or more.</param>
    /// <param name="maximum">The highest acceleration, 0 or more.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Sar(double acceleration = 0.02, double maximum = 0.2)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(acceleration);
        ArgumentOutOfRangeException.ThrowIfNegative(maximum);
        return new LiveIndicator<SarState, LiveBar, double>(new SarState(new SarPace(acceleration, acceleration, maximum)));
    }

    /// <summary>Chandelier exits, for a long and for a short position. See <see cref="TAMath"/>.Ce.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="multiplier">The number of average ranges between the extreme and the exit.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Long, double Short)> Ce(int timePeriod = 22, double multiplier = 3.0)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<CeState, LiveBar, (double Long, double Short)>(new CeState(timePeriod, multiplier));
    }

    /// <summary>Stops of Chande and Kroll. See <see cref="TAMath"/>.Cksp.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="multiplier">The number of average ranges between the extreme and the stop.</param>
    /// <param name="stopPeriod">The number of stops of which the extreme is kept (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double High, double Low)> Cksp(int timePeriod = 10, double multiplier = 1.0, int stopPeriod = 9)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        Check(stopPeriod, 1, nameof(stopPeriod));
        return new LiveIndicator<CkspState, LiveBar, (double High, double Low)>(new CkspState(timePeriod, multiplier, stopPeriod));
    }

    /// <summary>Alligator of Williams, not shifted. See <see cref="TAMath"/>.Alligator.</summary>
    /// <param name="jawPeriod">The number of bars of the jaw (from 1 to 100000).</param>
    /// <param name="teethPeriod">The number of bars of the teeth (from 1 to 100000).</param>
    /// <param name="lipsPeriod">The number of bars of the lips (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Jaw, double Teeth, double Lips)> Alligator(int jawPeriod = 13, int teethPeriod = 8, int lipsPeriod = 5)
    {
        Check(jawPeriod, 1, nameof(jawPeriod));
        Check(teethPeriod, 1, nameof(teethPeriod));
        Check(lipsPeriod, 1, nameof(lipsPeriod));
        return new LiveIndicator<AlligatorState, LiveBar, (double Jaw, double Teeth, double Lips)>(new AlligatorState(jawPeriod, teethPeriod, lipsPeriod));
    }

    /// <summary>Gator oscillator of Williams. See <see cref="TAMath"/>.Gator.</summary>
    /// <param name="jawPeriod">The number of bars of the jaw (from 1 to 100000).</param>
    /// <param name="jawShift">The number of bars by which the jaw is shifted (from 0 to 100000).</param>
    /// <param name="teethPeriod">The number of bars of the teeth (from 1 to 100000).</param>
    /// <param name="teethShift">The number of bars by which the teeth are shifted (from 0 to 100000).</param>
    /// <param name="lipsPeriod">The number of bars of the lips (from 1 to 100000).</param>
    /// <param name="lipsShift">The number of bars by which the lips are shifted (from 0 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Upper, double Lower)> Gator(int jawPeriod = 13, int jawShift = 8, int teethPeriod = 8, int teethShift = 5, int lipsPeriod = 5, int lipsShift = 3)
    {
        Check(jawPeriod, 1, nameof(jawPeriod));
        Check(jawShift, 0, nameof(jawShift));
        Check(teethPeriod, 1, nameof(teethPeriod));
        Check(teethShift, 0, nameof(teethShift));
        Check(lipsPeriod, 1, nameof(lipsPeriod));
        Check(lipsShift, 0, nameof(lipsShift));
        return new LiveIndicator<GatorState, LiveBar, (double Upper, double Lower)>(new GatorState(jawPeriod, jawShift, teethPeriod, teethShift, lipsPeriod, lipsShift));
    }

    /// <summary>Fractals of Williams: 100 at the bar that confirms a high or a low, else 0. See <see cref="TAMath"/>.Fractal.</summary>
    /// <param name="leftBars">The number of bars before the extreme (from 1 to 100000).</param>
    /// <param name="rightBars">The number of bars that confirm it (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (int High, int Low)> Fractal(int leftBars = 2, int rightBars = 2)
    {
        Check(leftBars, 1, nameof(leftBars));
        Check(rightBars, 1, nameof(rightBars));
        return new LiveIndicator<FractalState, LiveBar, (int High, int Low)>(new FractalState(leftBars, rightBars));
    }

    /// <summary>Fractal adaptive moving average. See <see cref="TAMath"/>.Frama.</summary>
    /// <param name="timePeriod">The number of bars of the window (even, from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Frama(int timePeriod = 16)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return timePeriod % 2 != 0
            ? throw new ArgumentOutOfRangeException(nameof(timePeriod), timePeriod, "Must be even.")
            : new LiveIndicator<FramaState, LiveBar, double>(new FramaState(timePeriod));
    }

    /// <summary>Fisher transform of the price. See <see cref="TAMath"/>.Fisher.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Fisher, double Trigger)> Fisher(int timePeriod = 10)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        return new LiveIndicator<FisherState, LiveBar, (double Fisher, double Trigger)>(new FisherState(timePeriod));
    }

    /// <summary>Stochastic with its J line, smoothed as Wilder does. See <see cref="TAMath"/>.Kdj.</summary>
    /// <param name="fastKPeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <param name="slowKPeriod">The number of bars of the average K (from 1 to 100000).</param>
    /// <param name="slowDPeriod">The number of bars of the average D (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double K, double D, double J)> Kdj(int fastKPeriod = 9, int slowKPeriod = 3, int slowDPeriod = 3)
    {
        Check(fastKPeriod, 1, nameof(fastKPeriod));
        Check(slowKPeriod, 1, nameof(slowKPeriod));
        Check(slowDPeriod, 1, nameof(slowDPeriod));
        return new LiveIndicator<KdjState, LiveBar, (double K, double D, double J)>(new KdjState(fastKPeriod, slowKPeriod, slowDPeriod));
    }

    /// <summary>Stochastic momentum index. See <see cref="TAMath"/>.Smi.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="fastPeriod">The number of bars of the fast average (from 2 to 100000).</param>
    /// <param name="slowPeriod">The number of bars of the slow average (from 2 to 100000).</param>
    /// <param name="signalPeriod">The number of bars of the signal (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Smi, double Signal)> Smi(int timePeriod = 13, int fastPeriod = 2, int slowPeriod = 25, int signalPeriod = 9)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        Check(fastPeriod, 2, nameof(fastPeriod));
        Check(slowPeriod, 2, nameof(slowPeriod));
        Check(signalPeriod, 2, nameof(signalPeriod));
        return new LiveIndicator<SmiState, LiveBar, (double Smi, double Signal)>(new SmiState(timePeriod, fastPeriod, slowPeriod, signalPeriod));
    }

    /// <summary>Premier stochastic oscillator. See <see cref="TAMath"/>.Pso.</summary>
    /// <param name="fastKPeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <param name="emaPeriod">The number of bars of the averages (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Pso(int fastKPeriod = 8, int emaPeriod = 5)
    {
        Check(fastKPeriod, 1, nameof(fastKPeriod));
        Check(emaPeriod, 1, nameof(emaPeriod));
        return new LiveIndicator<PsoState, LiveBar, double>(new PsoState(fastKPeriod, emaPeriod));
    }

    /// <summary>WaveTrend oscillator. See <see cref="TAMath"/>.WaveTrend.</summary>
    /// <param name="channelPeriod">The number of bars of the channel (from 2 to 100000).</param>
    /// <param name="averagePeriod">The number of bars of the average (from 1 to 100000).</param>
    /// <param name="signalPeriod">The number of bars of the signal (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Wave, double Signal)> WaveTrend(int channelPeriod = 10, int averagePeriod = 21, int signalPeriod = 4)
    {
        Check(channelPeriod, 2, nameof(channelPeriod));
        Check(averagePeriod, 1, nameof(averagePeriod));
        Check(signalPeriod, 1, nameof(signalPeriod));
        return new LiveIndicator<WaveTrendState, LiveBar, (double Wave, double Signal)>(new WaveTrendState(channelPeriod, averagePeriod, signalPeriod));
    }

    /// <summary>Convergence divergence measured in average ranges. See <see cref="TAMath"/>.Macdv.</summary>
    /// <param name="fastPeriod">The number of bars of the fast average (from 2 to 100000).</param>
    /// <param name="slowPeriod">The number of bars of the slow average (from 2 to 100000).</param>
    /// <param name="signalPeriod">The number of bars of the signal (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Macdv, double Signal, double Histogram)> Macdv(int fastPeriod = 12, int slowPeriod = 26, int signalPeriod = 9)
    {
        Check(fastPeriod, 2, nameof(fastPeriod));
        Check(slowPeriod, 2, nameof(slowPeriod));
        Check(signalPeriod, 1, nameof(signalPeriod));
        return new LiveIndicator<MacdvState, LiveBar, (double Macdv, double Signal, double Histogram)>(new MacdvState(Math.Min(fastPeriod, slowPeriod), Math.Max(fastPeriod, slowPeriod), signalPeriod));
    }

    /// <summary>Relative volatility index of the highs and the lows. See <see cref="TAMath"/>.Rvir.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <param name="stdDevPeriod">The number of bars of the standard deviation (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Rvir(int timePeriod = 14, int stdDevPeriod = 10)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        Check(stdDevPeriod, 2, nameof(stdDevPeriod));
        return new LiveIndicator<RvirState, LiveBar, double>(new RvirState(timePeriod, stdDevPeriod));
    }

    /// <summary>Volatility of Chaikin. See <see cref="TAMath"/>.Cvi.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 2 to 100000).</param>
    /// <param name="rocPeriod">The number of bars over which the change is measured (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Cvi(int timePeriod = 10, int rocPeriod = 10)
    {
        Check(timePeriod, 2, nameof(timePeriod));
        Check(rocPeriod, 1, nameof(rocPeriod));
        return new LiveIndicator<CviState, LiveBar, double>(new CviState(timePeriod, rocPeriod));
    }

    /// <summary>Mass index. See <see cref="TAMath"/>.Massi.</summary>
    /// <param name="fastPeriod">The number of bars of the averages (from 2 to 100000).</param>
    /// <param name="slowPeriod">The number of bars of the sum (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Massi(int fastPeriod = 9, int slowPeriod = 25)
    {
        Check(fastPeriod, 2, nameof(fastPeriod));
        Check(slowPeriod, 2, nameof(slowPeriod));
        return new LiveIndicator<MassiState, LiveBar, double>(new MassiState(fastPeriod, slowPeriod));
    }

    /// <summary>Bull and bear power of Elder. See <see cref="TAMath"/>.Eri.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Bull, double Bear)> Eri(int timePeriod = 13)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<EriState, LiveBar, (double Bull, double Bear)>(new EriState(timePeriod));
    }

    /// <summary>Accumulative swing index. See <see cref="TAMath"/>.Asi.</summary>
    /// <param name="limitMove">The largest move allowed in a day.</param>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Asi(double limitMove = 3.0)
        => new LiveIndicator<AsiState, LiveBar, double>(new AsiState(limitMove));

    /// <summary>Force index of Elder. See <see cref="TAMath"/>.Efi.</summary>
    /// <param name="timePeriod">The number of bars of the window (from 1 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Efi(int timePeriod = 13)
    {
        Check(timePeriod, 1, nameof(timePeriod));
        return new LiveIndicator<EfiState, LiveBar, double>(new EfiState(timePeriod));
    }

    /// <summary>Oscillator of Chaikin. See <see cref="TAMath"/>.AdOsc.</summary>
    /// <param name="fastPeriod">The number of bars of the fast average (from 2 to 100000).</param>
    /// <param name="slowPeriod">The number of bars of the slow average (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> AdOsc(int fastPeriod = 3, int slowPeriod = 10)
    {
        Check(fastPeriod, 2, nameof(fastPeriod));
        Check(slowPeriod, 2, nameof(slowPeriod));
        return new LiveIndicator<AdOscState, LiveBar, double>(new AdOscState(fastPeriod, slowPeriod));
    }

    /// <summary>Volume oscillator of Klinger. See <see cref="TAMath"/>.Kvo.</summary>
    /// <param name="fastPeriod">The number of bars of the fast average (from 2 to 100000).</param>
    /// <param name="slowPeriod">The number of bars of the slow average (from 2 to 100000).</param>
    /// <param name="signalPeriod">The number of bars of the signal (from 2 to 100000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, (double Value, double Signal)> Kvo(int fastPeriod = 34, int slowPeriod = 55, int signalPeriod = 13)
    {
        Check(fastPeriod, 2, nameof(fastPeriod));
        Check(slowPeriod, 2, nameof(slowPeriod));
        Check(signalPeriod, 2, nameof(signalPeriod));
        return new LiveIndicator<KvoState, LiveBar, (double Value, double Signal)>(new KvoState(fastPeriod, slowPeriod, signalPeriod));
    }

    /// <summary>Percentage volume oscillator. See <see cref="TAMath"/>.Pvo.</summary>
    /// <param name="fastPeriod">The number of bars of the fast average (from 2 to 10000).</param>
    /// <param name="slowPeriod">The number of bars of the slow average (from 2 to 10000).</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> Pvo(int fastPeriod = 12, int slowPeriod = 26)
    {
        Check(fastPeriod, 2, nameof(fastPeriod), 10000);
        Check(slowPeriod, 2, nameof(slowPeriod), 10000);
        return new LiveIndicator<PvoState, LiveBar, double>(new PvoState(Math.Min(fastPeriod, slowPeriod), Math.Max(fastPeriod, slowPeriod)));
    }

    /// <summary>Price volume trend. See <see cref="TAMath"/>.Pvt.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Pvt()
        => new LiveIndicator<PvtState, LiveBar, double>(new PvtState());

    /// <summary>Negative volume index. See <see cref="TAMath"/>.Nvi.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Nvi()
        => new LiveIndicator<VolumeIndexState, LiveBar, double>(new VolumeIndexState(false));

    /// <summary>Positive volume index. See <see cref="TAMath"/>.Pvi.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Pvi()
        => new LiveIndicator<VolumeIndexState, LiveBar, double>(new VolumeIndexState(true));

    /// <summary>Accumulation and distribution of Williams. See <see cref="TAMath"/>.Wad.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<LiveBar, double> Wad()
        => new LiveIndicator<WadState, LiveBar, double>(new WadState());

    /// <summary>Parabolic stop and reverse with its options for each side, negative for a short position. See <see cref="TAMath"/>.SarExt.</summary>
    /// <param name="startValue">The first stop: above 0 for a long position, below 0 for a short one, 0 to find out.</param>
    /// <param name="offsetOnReverse">How far to move the stop when the position turns, as a part of it, 0 or more.</param>
    /// <param name="accelerationInitLong">The first acceleration of a long position, 0 or more.</param>
    /// <param name="accelerationLong">The step of that acceleration, 0 or more.</param>
    /// <param name="accelerationMaxLong">The highest acceleration of a long position, 0 or more.</param>
    /// <param name="accelerationInitShort">The first acceleration of a short position, 0 or more.</param>
    /// <param name="accelerationShort">The step of that acceleration, 0 or more.</param>
    /// <param name="accelerationMaxShort">The highest acceleration of a short position, 0 or more.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<LiveBar, double> SarExt(
        double startValue = 0.0,
        double offsetOnReverse = 0.0,
        double accelerationInitLong = 0.02,
        double accelerationLong = 0.02,
        double accelerationMaxLong = 0.2,
        double accelerationInitShort = 0.02,
        double accelerationShort = 0.02,
        double accelerationMaxShort = 0.2)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offsetOnReverse);
        ArgumentOutOfRangeException.ThrowIfNegative(accelerationInitLong);
        ArgumentOutOfRangeException.ThrowIfNegative(accelerationLong);
        ArgumentOutOfRangeException.ThrowIfNegative(accelerationMaxLong);
        ArgumentOutOfRangeException.ThrowIfNegative(accelerationInitShort);
        ArgumentOutOfRangeException.ThrowIfNegative(accelerationShort);
        ArgumentOutOfRangeException.ThrowIfNegative(accelerationMaxShort);
        return new LiveIndicator<SarState, LiveBar, double>(new SarState(
            startValue,
            offsetOnReverse,
            new SarPace(accelerationInitLong, accelerationLong, accelerationMaxLong),
            new SarPace(accelerationInitShort, accelerationShort, accelerationMaxShort),
            true));
    }

    /// <summary>Average that follows the phase of the cycle, and the average that follows it. See <see cref="TAMath"/>.Mama.</summary>
    /// <param name="fastLimit">The highest weight of the last price, from 0.01 to 0.99.</param>
    /// <param name="slowLimit">The lowest weight of the last price, from 0.01 to 0.99.</param>
    /// <returns>The indicator, before its first bar.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An option is out of its range.</exception>
    public static LiveIndicator<double, (double Mama, double Fama)> Mama(double fastLimit = 0.5, double slowLimit = 0.05)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(fastLimit, 0.01);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(fastLimit, 0.99);
        ArgumentOutOfRangeException.ThrowIfLessThan(slowLimit, 0.01);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(slowLimit, 0.99);
        return new LiveIndicator<MamaState, double, (double Mama, double Fama)>(new MamaState(fastLimit, slowLimit));
    }

    /// <summary>Length of the dominant cycle, in bars. See <see cref="TAMath"/>.HtDcPeriod.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<double, double> HtDcPeriod()
        => new LiveIndicator<HtDcPeriodState, double, double>(new HtDcPeriodState());

    /// <summary>Phase of the dominant cycle, in degrees. See <see cref="TAMath"/>.HtDcPhase.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<double, double> HtDcPhase()
        => new LiveIndicator<HtDcPhaseState, double, double>(new HtDcPhaseState());

    /// <summary>Two components of the dominant cycle. See <see cref="TAMath"/>.HtPhasor.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<double, (double InPhase, double Quadrature)> HtPhasor()
        => new LiveIndicator<HtPhasorState, double, (double InPhase, double Quadrature)>(new HtPhasorState());

    /// <summary>Sine of the phase of the dominant cycle, and the same 45 degrees ahead. See <see cref="TAMath"/>.HtSine.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<double, (double Sine, double LeadSine)> HtSine()
        => new LiveIndicator<HtSineState, double, (double Sine, double LeadSine)>(new HtSineState());

    /// <summary>Mean price over the dominant cycle, smoothed. See <see cref="TAMath"/>.HtTrendline.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<double, double> HtTrendline()
        => new LiveIndicator<HtTrendlineState, double, double>(new HtTrendlineState());

    /// <summary>Whether the market follows a trend: 1, or 0 in a cycle. See <see cref="TAMath"/>.HtTrendMode.</summary>
    /// <returns>The indicator, before its first bar.</returns>
    public static LiveIndicator<double, int> HtTrendMode()
        => new LiveIndicator<HtTrendModeState, double, int>(new HtTrendModeState());

    /// <summary>Follows an indicator that has no method of its own here, if it depends only on the last bars.</summary>
    /// <param name="indicator">A function of <see cref="PriceIndicators"/> with its options, such as <c>prices => prices.LinearReg(14)</c>.</param>
    /// <returns>The indicator, before its first bar. Its value is that of the function on the whole series.</returns>
    /// <remarks>
    /// The function reads the last bars again for each new one, as many as it needs. It is tried here on made-up bars: one that
    /// depends on every bar since the first, such as an exponential average, is refused.
    /// </remarks>
    /// <exception cref="ArgumentException">The indicator depends on every bar since the first one, gives no value, or refuses its options.</exception>
    public static LiveIndicator<LiveBar, double> Of(Func<Prices, double[]> indicator)
        => Follow(indicator, output => [output], (output, bar) => output[bar]);

    /// <inheritdoc cref="Of(Func{Prices, double[]})"/>
    public static LiveIndicator<LiveBar, (double, double)> Of(Func<Prices, (double[], double[])> indicator)
        => Follow(indicator, outputs => [outputs.Item1, outputs.Item2], (outputs, bar) => (outputs.Item1[bar], outputs.Item2[bar]));

    /// <inheritdoc cref="Of(Func{Prices, double[]})"/>
    public static LiveIndicator<LiveBar, (double, double, double)> Of(Func<Prices, (double[], double[], double[])> indicator)
        => Follow(indicator, outputs => [outputs.Item1, outputs.Item2, outputs.Item3], (outputs, bar) => (outputs.Item1[bar], outputs.Item2[bar], outputs.Item3[bar]));

    /// <inheritdoc cref="Of(Func{Prices, double[]})"/>
    public static LiveIndicator<LiveBar, (double, double, double, double)> Of(Func<Prices, (double[], double[], double[], double[])> indicator)
        => Follow(indicator, outputs => [outputs.Item1, outputs.Item2, outputs.Item3, outputs.Item4], (outputs, bar) => (outputs.Item1[bar], outputs.Item2[bar], outputs.Item3[bar], outputs.Item4[bar]));

    private static LiveIndicator<LiveBar, TOutput> Follow<TSeries, TOutput>(
        Func<Prices, TSeries> indicator, Func<TSeries, double[][]> split, Func<TSeries, int, TOutput> valueAt)
    {
        ArgumentNullException.ThrowIfNull(indicator);
        int lookback = WindowProbe.Lookback(prices => split(indicator(prices)), nameof(indicator));
        return new LiveIndicator<WindowState<TSeries, TOutput>, LiveBar, TOutput>(new WindowState<TSeries, TOutput>(indicator, valueAt, lookback));
    }

    private static void Check(int period, int least, string name, int most = ValidationHelper.MaxPeriod)
    {
        if (period < least || period > most)
        {
            throw new ArgumentOutOfRangeException(name, period, $"Must be from {least} to {most}.");
        }
    }
}
