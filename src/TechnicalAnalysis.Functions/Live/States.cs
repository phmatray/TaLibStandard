// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

internal struct SmaState(int period) : ILiveState<double, double>
{
    private Window _window = new(period);
    private double _sum;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _window.Add(input);
        _sum += input;
        if (++_count < period)
        {
            return double.NaN;
        }

        _count = period;
        double average = _sum / period;
        _sum -= _window[period - 1];
        return average;
    }
}

internal struct EmaState(int period, double factor) : ILiveState<double, double>
{
    private EmaStage _average = new(period, factor);
    private int _count;

    public EmaState(int period)
        : this(period, 2.0 / (period + 1))
    {
    }

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _average.Add(input);
        _count = Math.Min(_count + 1, period);
        return _count == period ? _average.Value : double.NaN;
    }
}

internal struct DemaState(int period) : ILiveState<double, double>
{
    private EmaState _once = new(period);
    private EmaState _twice = new(period);

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double once = _once.Next(input);
        return double.IsNaN(once) ? double.NaN : (2.0 * once) - _twice.Next(once);
    }
}

internal struct TemaState(int period) : ILiveState<double, double>
{
    private EmaState _once = new(period);
    private EmaState _twice = new(period);
    private EmaState _thrice = new(period);

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double once = _once.Next(input);
        double twice = double.IsNaN(once) ? double.NaN : _twice.Next(once);
        return double.IsNaN(twice) ? double.NaN : (3.0 * once) - (3.0 * twice) + _thrice.Next(twice);
    }
}

internal struct WmaState(int period) : ILiveState<double, double>
{
    private Window _window = new(period);
    private double _sum;
    private double _weighted;
    private double _leaving;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _window.Add(input);
        if (++_count < period)
        {
            _sum += input;
            _weighted += input * _count;
            return double.NaN;
        }

        _count = period;
        _sum += input;
        _sum -= _leaving;
        _weighted += input * period;
        _leaving = _window[period - 1];
        double average = _weighted / ((period * (long)(period + 1)) >> 1);
        _weighted -= _sum;
        return average;
    }
}

internal struct RsiState(int period) : ILiveState<double, double>
{
    private readonly double _inverse = 1.0 / period;
    private double _previous;
    private double _gain;
    private double _loss;
    private int _moves = -1;

    public static double Nothing => double.NaN;

    /// <summary>The gains less the losses, from -100 to 100.</summary>
    public readonly double Momentum => 100.0 * TAFunc.SafeDiv(_gain - _loss, _gain + _loss);

    public double Next(double input)
    {
        double move = input - _previous;
        _previous = input;
        if (++_moves == 0)
        {
            return double.NaN;
        }

        double gain = Math.Max(move, 0.0);
        if (_moves > period)
        {
            _moves = period + 1;
            _loss *= period - 1;
            _gain *= period - 1;
        }

        _gain += gain;
        _loss += gain - move;
        if (_moves < period)
        {
            return double.NaN;
        }

        _loss *= _inverse;
        _gain *= _inverse;
        return TAFunc.RsiFromGainAndLoss(_gain, _gain + _loss);
    }
}

internal struct MacdState(int fastPeriod, double fastFactor, int slowPeriod, double slowFactor, int signalPeriod)
    : ILiveState<double, (double Macd, double Signal, double Histogram)>
{
    private EmaState _fast = new(fastPeriod, fastFactor);
    private EmaState _slow = new(slowPeriod, slowFactor);
    private EmaState _signal = new(signalPeriod);
    private int _skipped;

    public MacdState(int fastPeriod, int slowPeriod, int signalPeriod)
        : this(fastPeriod, 2.0 / (fastPeriod + 1), slowPeriod, 2.0 / (slowPeriod + 1), signalPeriod)
    {
    }

    public static (double Macd, double Signal, double Histogram) Nothing => (double.NaN, double.NaN, double.NaN);

    public (double Macd, double Signal, double Histogram) Next(double input)
    {
        // The two averages have their first value at the same bar.
        double fast = _skipped < slowPeriod - fastPeriod ? double.NaN : _fast.Next(input);
        _skipped = Math.Min(_skipped + 1, slowPeriod);
        double macd = fast - _slow.Next(input);
        double signal = double.IsNaN(macd) ? double.NaN : _signal.Next(macd);
        return double.IsNaN(signal) ? Nothing : (macd, signal, macd - signal);
    }
}

internal struct StdDevState(int period, double deviations) : ILiveState<double, double>
{
    private Window _window = new(period);
    private RollingVariance _variance;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _window.Add(input);
        if (++_count < period)
        {
            return double.NaN;
        }

        _variance = _count == period ? new RollingVariance(_window.Values, period) : _variance;
        _count = period + 1;
        double variance = _variance.MoveTo(_window.Last);
        return variance > 0.0 ? Math.Sqrt(variance) * deviations : 0.0;
    }
}

internal struct BollingerBandsState(int period, double deviationsUp, double deviationsDown) : ILiveState<double, (double Upper, double Middle, double Lower)>
{
    private SmaState _average = new(period);
    private StdDevState _deviation = new(period, 1.0);

    public static (double Upper, double Middle, double Lower) Nothing => (double.NaN, double.NaN, double.NaN);

    public (double Upper, double Middle, double Lower) Next(double input)
    {
        double average = _average.Next(input);
        double deviation = _deviation.Next(input);
        return (average + (deviation * deviationsUp), average, average - (deviation * deviationsDown));
    }
}

internal struct MomState(int period, bool percentage) : ILiveState<double, double>
{
    private Window _window = new(period);
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _window.Add(input);
        if (_count < period)
        {
            _count++;
            return double.NaN;
        }

        double before = _window[period];
        return !percentage ? input - before : before != 0.0 ? ((input / before) - 1.0) * 100.0 : 0.0;
    }
}

internal struct ExtremeState(int period, bool lowest) : ILiveState<double, double>
{
    private Window _window = new(period);
    private double _extreme;
    private int _age;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double value = lowest ? -input : input;
        _window.Add(value);
        _count = Math.Min(_count + 1, period);
        if (_count == 1 || value >= _extreme)
        {
            _extreme = value;
            _age = 0;
        }
        else if (++_age == period)
        {
            // ponytail: O(period) when the extreme leaves the window. A queue of candidates would do without, but Peek could not copy it.
            ReadOnlySpan<double> window = _window.Newest(period);
            int best = 0;
            for (int i = 1; i < period; i++)
            {
                best = window[i] >= window[best] ? i : best;
            }

            _extreme = window[best];
            _age = period - 1 - best;
        }

        return _count < period ? double.NaN : lowest ? -_extreme : _extreme;
    }
}

internal struct AverageRangeState(int period, double alpha, double beta) : ILiveState<LiveBar, double>
{
    private double _close;
    private double _average;
    private int _ranges = -1;

    public AverageRangeState(int period)
        : this(period, 1.0 - ((double)(period - 1) / period), (double)(period - 1) / period)
    {
    }

    public static AverageRangeState Wilder(int period) => new(period, 1.0 / period, 1.0 - (1.0 / period));

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double range = TAFunc.TrueRangeOf(_close, input.High, input.Low);
        _close = input.Close;
        if (++_ranges > period)
        {
            _ranges = period + 1;
            return _average = Math.FusedMultiplyAdd(beta, _average, alpha * range);
        }

        if (_ranges > 0)
        {
            _average += range;
        }

        return _ranges < period ? double.NaN : _average /= period;
    }
}

internal struct NatrState(int period) : ILiveState<LiveBar, double>
{
    private AverageRangeState _range = AverageRangeState.Wilder(period);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double range = _range.Next(input);
        return double.IsNaN(range) || period == 1 ? range : TAFunc.SafeDiv(range, input.Close) * 100.0;
    }
}

internal struct DirectionalState(int period, DirectionalOutput output) : ILiveState<LiveBar, double>
{
    private readonly double _alpha = 1.0 / period;
    private DirectionalMovement _movement;
    private LiveBar _previous;
    private double _value;
    private int _moves = -1;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        if (++_moves > 0)
        {
            _movement.Add(_previous, input, _moves < period ? 1.0 : 1.0 - _alpha);
        }

        _previous = input;
        if (_moves < period)
        {
            return double.NaN;
        }

        if (output != DirectionalOutput.Adx)
        {
            _moves = period;
            return _value = output switch
            {
                DirectionalOutput.PlusDI => _movement.PlusDI,
                DirectionalOutput.MinusDI => _movement.MinusDI,
                DirectionalOutput.Dx or DirectionalOutput.Adx or _ => _movement.Index(_value)
            };
        }

        if (_moves >= 2 * period)
        {
            _moves = 2 * period;
            return _value += (_movement.Index(_value) - _value) * _alpha;
        }

        _value += _movement.Index(0.0);
        return _moves < (2 * period) - 1 ? double.NaN : _value /= period;
    }
}

internal enum DirectionalOutput
{
    PlusDI,
    MinusDI,
    Dx,
    Adx
}

internal struct FastKState(int period) : ILiveState<LiveBar, double>
{
    private ExtremeState _highest = new(period, false);
    private ExtremeState _lowest = new(period, true);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double highest = _highest.Next(input.High);
        double lowest = _lowest.Next(input.Low);
        return double.IsNaN(highest) ? double.NaN : TAFunc.PercentOfRange(input.Close - lowest, lowest, highest);
    }
}

internal struct StochFState(int kPeriod, int dPeriod) : ILiveState<LiveBar, (double K, double D)>
{
    private FastKState _k = new(kPeriod);
    private SmaState _d = new(dPeriod);

    public static (double K, double D) Nothing => (double.NaN, double.NaN);

    public (double K, double D) Next(LiveBar input)
    {
        double k = _k.Next(input);
        double d = double.IsNaN(k) ? double.NaN : _d.Next(k);
        return double.IsNaN(d) ? Nothing : (k, d);
    }
}

internal struct StochState(int kPeriod, int slowKPeriod, int slowDPeriod) : ILiveState<LiveBar, (double K, double D)>
{
    private FastKState _fastK = new(kPeriod);
    private SmaState _k = new(slowKPeriod);
    private SmaState _d = new(slowDPeriod);

    public static (double K, double D) Nothing => (double.NaN, double.NaN);

    public (double K, double D) Next(LiveBar input)
    {
        double fastK = _fastK.Next(input);
        double k = double.IsNaN(fastK) ? double.NaN : _k.Next(fastK);
        double d = double.IsNaN(k) ? double.NaN : _d.Next(k);
        return double.IsNaN(d) ? Nothing : (k, d);
    }
}

internal struct StochRsiState(int period, int kPeriod, int dPeriod) : ILiveState<double, (double K, double D)>
{
    private RsiState _rsi = new(period);
    private StochFState _stochastic = new(kPeriod, dPeriod);

    public static (double K, double D) Nothing => (double.NaN, double.NaN);

    public (double K, double D) Next(double input)
    {
        double rsi = _rsi.Next(input);
        return double.IsNaN(rsi) ? Nothing : _stochastic.Next(new LiveBar(rsi, rsi, rsi, rsi));
    }
}

internal struct WillRState(int period) : ILiveState<LiveBar, double>
{
    private ExtremeState _highest = new(period, false);
    private ExtremeState _lowest = new(period, true);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double highest = _highest.Next(input.High);
        double lowest = _lowest.Next(input.Low);
        return double.IsNaN(highest) ? double.NaN : -TAFunc.PercentOfRange(highest - input.Close, lowest, highest);
    }
}

internal struct CciState(int period) : ILiveState<LiveBar, double>
{
    private Window _window = new(period);
    private int _oldest;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double typical = (input.High + input.Low + input.Close) / 3.0;
        _window.Add(typical);
        _oldest = _oldest + 1 == period ? 0 : _oldest + 1;
        if (++_count < period)
        {
            return double.NaN;
        }

        _count = period;

        // In the order of the array of TAFunc.Cci, for the same rounding.
        ReadOnlySpan<double> window = _window.Newest(period);
        ReadOnlySpan<double> first = window[((period - _oldest) % period)..];
        ReadOnlySpan<double> second = window[..(period - first.Length)];
        double average = 0.0;
        foreach (double value in first)
        {
            average += value;
        }

        foreach (double value in second)
        {
            average += value;
        }

        average /= period;
        double distance = 0.0;
        foreach (double value in first)
        {
            distance += Math.Abs(value - average);
        }

        foreach (double value in second)
        {
            distance += Math.Abs(value - average);
        }

        double last = typical - average;
        return TAFunc.IsZero(last) || TAFunc.IsZero(distance) ? 0.0 : last / (0.015 * (distance / period));
    }
}

internal struct MfiState(int period) : ILiveState<LiveBar, double>
{
    private Window _flows = new(period);
    private double _previous;
    private double _positive;
    private double _negative;
    private int _still;
    private int _moves = -1;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double typical = (input.High + input.Low + input.Close) / 3.0;
        double move = typical - _previous;
        bool moved = Math.Abs(move) > TAFunc.ZeroEpsilon * (Math.Abs(typical) + Math.Abs(_previous));
        _previous = typical;
        if (_moves < period)
        {
            _moves++;
        }

        if (_moves == 0)
        {
            return double.NaN;
        }

        double flow = moved ? Math.CopySign(typical * input.Volume, move) : 0.0;
        _flows.Add(flow);
        double leaving = _flows[period];
        _positive -= Math.Max(leaving, 0.0);
        _negative -= Math.Max(-leaving, 0.0);
        _positive += Math.Max(flow, 0.0);
        _negative += Math.Max(-flow, 0.0);
        _still = flow == 0.0 ? Math.Min(_still + 1, period) : 0;
        if (_still == period)
        {
            _positive = _negative = 0.0;
        }

        if (_moves < period)
        {
            return double.NaN;
        }

        double total = _positive + _negative;
        return total > 0.0 ? 100.0 * (Math.Clamp(_positive, 0.0, total) / total) : 0.0;
    }
}

internal struct ObvState() : ILiveState<LiveBar, double>
{
    private double _total;
    private double _previous;
    private bool _started;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        _total += !_started || input.Close > _previous ? input.Volume : input.Close < _previous ? -input.Volume : 0.0;
        _started = true;
        _previous = input.Close;
        return _total;
    }
}

internal struct AdState() : ILiveState<LiveBar, double>
{
    private double _total;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double range = input.High - input.Low;
        if (range > 0.0)
        {
            _total += (input.Close - input.Low - (input.High - input.Close)) / range * input.Volume;
        }

        return _total;
    }
}

internal struct VwapState() : ILiveState<LiveBar, double>
{
    private double _money;
    private double _volume;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        _money += (input.High + input.Low + input.Close) / 3.0 * input.Volume;
        _volume += input.Volume;
        return _volume > 0.0 ? _money / _volume : 0.0;
    }
}

internal struct DonchianState(int period) : ILiveState<LiveBar, (double Upper, double Middle, double Lower)>
{
    private ExtremeState _highest = new(period, false);
    private ExtremeState _lowest = new(period, true);

    public static (double Upper, double Middle, double Lower) Nothing => (double.NaN, double.NaN, double.NaN);

    public (double Upper, double Middle, double Lower) Next(LiveBar input)
    {
        double highest = _highest.Next(input.High);
        double lowest = _lowest.Next(input.Low);
        return (highest, (highest + lowest) / 2.0, lowest);
    }
}

internal struct KcState(int period, int rangePeriod, double deviations) : ILiveState<LiveBar, (double Upper, double Middle, double Lower)>
{
    private EmaState _average = new(period);
    private readonly int _firstBar = Math.Max(period - 1, rangePeriod);
    private AverageRangeState _range = AverageRangeState.Wilder(rangePeriod);
    private int _bar = -1;

    public static (double Upper, double Middle, double Lower) Nothing => (double.NaN, double.NaN, double.NaN);

    public (double Upper, double Middle, double Lower) Next(LiveBar input)
    {
        // The average and the range have their first value at the same bar.
        _bar = Math.Min(_bar + 1, _firstBar);
        double average = _bar < _firstBar - (period - 1) ? double.NaN : _average.Next((input.High + input.Low + input.Close) / 3.0);
        double distance = _bar < _firstBar - rangePeriod ? double.NaN : _range.Next(input) * deviations;
        return double.IsNaN(average + distance) ? Nothing : (average + distance, average, average - distance);
    }
}

internal struct SupertrendState(int period, double multiplier) : ILiveState<LiveBar, (double Value, int Trend)>
{
    private AverageRangeState _range = new(period);
    private double _upper;
    private double _lower;
    private double _close;
    private int _trend;

    public static (double Value, int Trend) Nothing => (double.NaN, 0);

    public (double Value, int Trend) Next(LiveBar input)
    {
        double band = _range.Next(input) * multiplier;
        if (double.IsNaN(band))
        {
            return Nothing;
        }

        double median = (input.High + input.Low) / 2.0;
        double upper = median + band;
        double lower = median - band;
        if (_trend == 0)
        {
            (_upper, _lower, _trend) = (upper, lower, 1);
        }
        else
        {
            _upper = upper < _upper || _close > _upper ? upper : _upper;
            _lower = lower > _lower || _close < _lower ? lower : _lower;
            _trend = _trend > 0 ? input.Close < _lower ? -1 : 1 : input.Close > _upper ? 1 : -1;
        }

        _close = input.Close;
        return (_trend > 0 ? _lower : _upper, _trend);
    }
}
