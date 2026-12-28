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

    private static void Check(int period, int least, string name)
    {
        if (ValidationHelper.ValidatePeriodRange(period, least) != Success)
        {
            throw new ArgumentOutOfRangeException(name, period, $"Must be from {least} to {ValidationHelper.MaxPeriod}.");
        }
    }
}
