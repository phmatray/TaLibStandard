// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>Chains of states: a stage waits until the one before has a value.</summary>
internal static class LiveChain
{
    public static double Feed<TState>(this ref TState state, double input)
        where TState : struct, ILiveState<double, double>
        => double.IsNaN(input) ? double.NaN : state.Next(input);

    // Rounded as in TaLibCore: on a flat market some indicators divide one rounding error by another.
    public static double Factor(int period) => 1.0 - ((double)(period - 1) / (period + 1));

    public static EmaState Smooth(int period) => new(period, Factor(period));

    public static double Typical(this in LiveBar bar) => (bar.High + bar.Low + bar.Close) / 3.0;

    public static double Median(this in LiveBar bar) => (bar.High + bar.Low) / 2.0;
}

internal struct CumSumState() : ILiveState<double, double>
{
    private double _total;

    public static double Nothing => double.NaN;

    public double Next(double input) => _total += input;
}

internal struct RmaState(int period) : ILiveState<double, double>
{
    private readonly double _kept = (double)(period - 1) / period;
    private double _average;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        if (_count == period)
        {
            return _average = Math.FusedMultiplyAdd(_kept, _average, (1.0 - _kept) * input);
        }

        _average += input;
        return ++_count < period ? double.NaN : _average /= period;
    }
}

internal struct CmoState(int period) : ILiveState<double, double>
{
    private RsiState _rsi = new(period);

    public static double Nothing => double.NaN;

    public double Next(double input) => double.IsNaN(_rsi.Next(input)) ? double.NaN : _rsi.Momentum;
}

internal struct DoscState(int period, int firstPeriod, int secondPeriod, int signalPeriod) : ILiveState<double, double>
{
    private RsiState _rsi = new(period);
    private EmaState _first = LiveChain.Smooth(firstPeriod);
    private EmaState _second = LiveChain.Smooth(secondPeriod);
    private SmaState _signal = new(signalPeriod);

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double smoothed = _second.Feed(_first.Feed(_rsi.Next(input)));
        return smoothed - _signal.Feed(smoothed);
    }
}

internal struct KamaState(int period) : ILiveState<double, double>
{
    private const double Slowest = 2.0 / 31.0;
    private const double Span = (2.0 / 3.0) - Slowest;

    private Window _window = new(period + 1);
    private double _path;
    private double _average;
    private int _flat;
    private int _count = -1;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double step = _count < 0 ? 0.0 : Math.Abs(input - _window[0]);
        _window.Add(input);
        _count = Math.Min(_count + 1, period + 1);
        if (_count > period)
        {
            _path -= Math.Abs(_window[period] - _window[period + 1]);
        }

        _path += step;
        _flat = step <= 0.0 ? Math.Min(_flat + 1, period) : 0;
        if (_count < period)
        {
            _average = input;
            return double.NaN;
        }

        if (_flat == period)
        {
            _path = 0.0;
        }

        double move = input - _window[period];
        double efficiency = _path <= 0.0 || _path <= move ? 1.0 : Math.Min(1.0, Math.Abs(move / _path));
        double factor = (efficiency * Span) + Slowest;
        return _average += (input - _average) * (factor * factor);
    }
}

internal struct T3State : ILiveState<double, double>
{
    private readonly double _c1;
    private readonly double _c2;
    private readonly double _c3;
    private readonly double _c4;
    private EmaState _e1;
    private EmaState _e2;
    private EmaState _e3;
    private EmaState _e4;
    private EmaState _e5;
    private EmaState _e6;

    public T3State(int period, double factor)
    {
        double square = factor * factor;
        _c1 = -(square * factor);
        _c2 = 3.0 * (square - _c1);
        _c3 = (-6.0 * square) - (3.0 * (factor - _c1));
        _c4 = 1.0 + (3.0 * factor) - _c1 + (3.0 * square);
        _e1 = _e2 = _e3 = _e4 = _e5 = _e6 = new EmaState(period);
    }

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double e3 = _e3.Feed(_e2.Feed(_e1.Next(input)));
        double e4 = _e4.Feed(e3);
        double e5 = _e5.Feed(e4);
        return (_c1 * _e6.Feed(e5)) + (_c2 * e5) + (_c3 * e4) + (_c4 * e3);
    }
}

internal struct TrixState(int period) : ILiveState<double, double>
{
    private EmaState _once = new(period);
    private EmaState _twice = new(period);
    private EmaState _thrice = new(period);
    private MomState _change = new(1, true);

    public static double Nothing => double.NaN;

    public double Next(double input) => _change.Feed(_thrice.Feed(_twice.Feed(_once.Next(input))));
}

internal struct TsiState(int firstPeriod, int secondPeriod) : ILiveState<double, double>
{
    private EmaState _move = LiveChain.Smooth(firstPeriod);
    private EmaState _smoothMove = LiveChain.Smooth(secondPeriod);
    private EmaState _size = LiveChain.Smooth(firstPeriod);
    private EmaState _smoothSize = LiveChain.Smooth(secondPeriod);
    private double _previous = double.NaN;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double change = input - _previous;
        _previous = input;
        double move = _smoothMove.Feed(_move.Feed(change));
        double size = _smoothSize.Feed(_size.Feed(Math.Abs(change)));
        return size < TAFunc.SmallestNormal ? 0.0 : 100.0 * move / size;
    }
}

internal struct ZlemaState(int period) : ILiveState<double, double>
{
    private readonly int _lag = (period - 1) / 2;
    private Window _window = new((period - 1) / 2);
    private EmaState _average = LiveChain.Smooth(period);
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _window.Add(input);
        if (_count < _lag)
        {
            _count++;
            return double.NaN;
        }

        return _average.Next((2.0 * input) - _window[_lag]);
    }
}

internal struct VidyaState(int period, int momentumPeriod) : ILiveState<double, double>
{
    private readonly double _factor = 2.0 / (period + 1);
    private Window _moves = new(momentumPeriod);
    private double _previous;
    private double _gain;
    private double _loss;
    private double _average;
    private int _still;
    private int _count = -1;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        // Without smoothing, it is the price itself.
        if (period == 1)
        {
            return input;
        }

        if (_count < momentumPeriod)
        {
            _count++;
        }

        if (_count == 0)
        {
            _previous = _average = input;
            return double.NaN;
        }

        double move = input - _previous;
        _previous = input;
        _moves.Add(move);
        double leaving = _moves[momentumPeriod];
        _gain += Math.Max(move, 0.0) - Math.Max(leaving, 0.0);
        _loss += Math.Max(-move, 0.0) - Math.Max(-leaving, 0.0);
        _still = move == 0.0 ? Math.Min(_still + 1, momentumPeriod) : 0;
        if (_still == momentumPeriod)
        {
            _gain = _loss = 0.0;
        }

        double total = _gain + _loss;
        double factor = total <= 0.0 ? 0.0 : _factor * Math.Abs((_gain - _loss) / total);
        _average = Math.FusedMultiplyAdd(input - _average, factor, _average);
        return _count < momentumPeriod ? double.NaN : _average;
    }
}

internal struct McgdState(int period) : ILiveState<double, double>
{
    private double _average;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        if (_count == 0)
        {
            _average = input;
        }
        else
        {
            double ratio = input / _average;
            double next = _average + ((input - _average) / (period * (ratio * ratio * (ratio * ratio))));
            _average = double.IsFinite(next) ? next : _average;
        }

        _count = Math.Min(_count + 1, period);
        return _count < period ? double.NaN : _average;
    }
}

/// <summary>A recursive filter of two poles, on the last three prices.</summary>
internal struct FilterState(double a1, double a2, double b0, double b1, double b2) : ILiveState<double, double>
{
    private readonly bool _startsAtPrice;
    private readonly int _copied;
    private readonly int _lookback;
    private double _x1;
    private double _x2;
    private double _y1;
    private double _y2;
    private int _count;

    private FilterState(double a1, double a2, double b0, double b1, double b2, bool startsAtPrice, int copied, int lookback)
        : this(a1, a2, b0, b1, b2)
    {
        _startsAtPrice = startsAtPrice;
        _copied = copied;
        _lookback = lookback;
    }

    public static double Nothing => double.NaN;

    public static FilterState SuperSmoother(int period)
    {
        if (period == 1)
        {
            return new FilterState(0.0, 0.0, 1.0, 0.0, 0.0);
        }

        // The constants of Ehlers, rounded as he gave them.
        double a = Math.Exp(-1.414 * 3.14159 / period);
        double sine = Math.Sin(1.414 * Math.PI / (2.0 * period));
        double c2 = 2.0 * a * (1.0 - (2.0 * sine * sine));
        double c3 = -(a * a);
        double c1 = 0.5 * (1.0 - c2 - c3);
        return new FilterState(c2, c3, c1, c1, 0.0, true, 3, Math.Max(period - 1, 3));
    }

    public static FilterState HighPass2(int period)
    {
        double alpha = TwoPoleAlpha(period);
        double gain = (1.0 - (alpha / 2.0)) * (1.0 - (alpha / 2.0));
        return new FilterState(2.0 * (1.0 - alpha), -((1.0 - alpha) * (1.0 - alpha)), gain, -2.0 * gain, gain);
    }

    public static FilterState BandPass(int period, double delta)
    {
        double beta = Math.Cos(2.0 * Math.PI / period);
        double angle = 4.0 * Math.PI * delta / period;
        double alpha = (1.0 - Math.Sin(angle)) / Math.Cos(angle);
        double gain = (1.0 - alpha) / 2.0;
        return new FilterState(beta * (1.0 + alpha), -alpha, gain, 0.0, -gain);
    }

    public static FilterState Butterworth(int period)
    {
        double alpha = TwoPoleAlpha(period);
        double gain = alpha * alpha / 4.0;
        return new FilterState(2.0 * (1.0 - alpha), -((1.0 - alpha) * (1.0 - alpha)), gain, 2.0 * gain, gain, true, 0, 0);
    }

    public static FilterState Gauss(int period)
    {
        double alpha = TwoPoleAlpha(period);
        return new FilterState(2.0 * (1.0 - alpha), -((1.0 - alpha) * (1.0 - alpha)), alpha * alpha, 0.0, 0.0, true, 0, 0);
    }

    public static FilterState HighPass(int period)
    {
        (double sine, double cosine) = Math.SinCos(Math.PI / period);
        double alpha = 2.0 * sine * (cosine - sine) / (1.0 - (2.0 * sine * sine));
        double gain = 1.0 - (alpha / 2.0);
        return new FilterState(1.0 - alpha, 0.0, gain, -gain, 0.0);
    }

    public double Next(double input)
    {
        if (_count == 0)
        {
            _x1 = _x2 = input;
            _y1 = _y2 = _startsAtPrice ? input : 0.0;
        }

        double value = _count < _copied
            ? input
            : Math.FusedMultiplyAdd(a1, _y1, Math.FusedMultiplyAdd(a2, _y2, (b0 * input) + (b1 * _x1) + (b2 * _x2)));
        (_x2, _x1) = (_x1, input);
        (_y2, _y1) = (_y1, value);
        bool early = _count < _lookback;
        _count = Math.Min(_count + 1, Math.Max(_lookback, 3));
        return early ? double.NaN : value;
    }

    private static double TwoPoleAlpha(int period)
    {
        double sine = Math.Sin(Math.PI / period);
        double beta = 2.415 * (2.0 * sine * sine);
        return -beta + Math.Sqrt(Math.FusedMultiplyAdd(beta, beta, 2.0 * beta));
    }
}

internal struct RviState(int period, int deviationPeriod) : ILiveState<double, double>
{
    private StdDevState _deviation = new(deviationPeriod, 1.0);
    private RmaState _up = new(period);
    private RmaState _down = new(period);
    private double _previous;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double deviation = _deviation.Next(input);
        double move = input - _previous;
        _previous = input;
        if (double.IsNaN(deviation))
        {
            return double.NaN;
        }

        double up = _up.Next(move > 0.0 ? deviation : 0.0);
        double total = up + _down.Next(move < 0.0 ? deviation : 0.0);
        return total == 0.0 ? 50.0 : 100.0 * (up / total);
    }
}

internal struct RvirState(int period, int deviationPeriod) : ILiveState<LiveBar, double>
{
    private RviState _high = new(period, deviationPeriod);
    private RviState _low = new(period, deviationPeriod);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input) => 0.5 * (_high.Next(input.High) + _low.Next(input.Low));
}

internal struct StcState(int fastPeriod, int slowPeriod, int cyclePeriod) : ILiveState<double, double>
{
    private readonly int _late = slowPeriod - fastPeriod;
    private EmaState _fast = LiveChain.Smooth(fastPeriod);
    private EmaState _slow = LiveChain.Smooth(slowPeriod);
    private CycleStage _first = new(cyclePeriod);
    private CycleStage _second = new(cyclePeriod);
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double fast = _count < _late ? double.NaN : _fast.Next(input);
        _count = Math.Min(_count + 1, _late);
        return _second.Feed(_first.Feed(fast - _slow.Next(input)));
    }
}

internal struct CycleStage(int period) : ILiveState<double, double>
{
    private ExtremeState _highest = new(period, false);
    private ExtremeState _lowest = new(period, true);
    private double _place;
    private double _smoothed = double.NaN;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double highest = _highest.Next(input);
        double lowest = _lowest.Next(input);
        if (double.IsNaN(highest))
        {
            return double.NaN;
        }

        if (highest > lowest)
        {
            _place = (input - lowest) / (highest - lowest) * 100.0;
        }

        return _smoothed = double.IsNaN(_smoothed) ? _place : Math.FusedMultiplyAdd(0.5, _place - _smoothed, _smoothed);
    }
}

internal struct CrsiState(int period, int streakPeriod, int rankPeriod) : ILiveState<double, double>
{
    private readonly int _lookback = Math.Max(Math.Max(period, streakPeriod + 1), rankPeriod + 1);
    private RsiState _rsi = new(period);
    private RsiState _streakRsi = new(streakPeriod);
    private Window _changes = new(rankPeriod);
    private double _previous;
    private double _streak;
    private int _count = -1;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        double before = _previous;
        _previous = input;
        _count = Math.Min(_count + 1, _lookback);
        double rsi = _rsi.Next(input);
        if (_count == 0)
        {
            return double.NaN;
        }

        _streak = input > before ? Math.Max(_streak, 0.0) + 1.0 : input < before ? Math.Min(_streak, 0.0) - 1.0 : 0.0;
        double streakRsi = _streakRsi.Next(_streak);
        double change = before != 0.0 ? (input - before) / before : 0.0;
        _changes.Add(change);
        if (_count < _lookback)
        {
            return double.NaN;
        }

        int below = 0;
        for (int i = 1; i <= rankPeriod; i++)
        {
            below += _changes[i] < change ? 1 : 0;
        }

        return (rsi + streakRsi + (100.0 * below / rankPeriod)) / 3.0;
    }
}

internal struct PvoState(int fastPeriod, int slowPeriod) : ILiveState<LiveBar, double>
{
    private EmaState _fast = LiveChain.Smooth(fastPeriod);
    private EmaState _slow = LiveChain.Smooth(slowPeriod);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double fast = _fast.Next(input.Volume);
        double slow = _slow.Next(input.Volume);
        return TAFunc.SafeDiv(fast - slow, slow) * 100.0;
    }
}

internal struct AdOscState(int fastPeriod, int slowPeriod) : ILiveState<LiveBar, double>
{
    private readonly int _bars = Math.Max(fastPeriod, slowPeriod);
    private readonly double _fastFactor = 2.0 / (fastPeriod + 1);
    private readonly double _slowFactor = 2.0 / (slowPeriod + 1);
    private AdState _line = new();
    private double _fast;
    private double _slow;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double line = _line.Next(input);
        (_fast, _slow) = _count == 0 ? (line, line) : (_fast + (_fastFactor * (line - _fast)), _slow + (_slowFactor * (line - _slow)));
        _count = Math.Min(_count + 1, _bars);
        return _count < _bars ? double.NaN : _fast - _slow;
    }
}

internal struct AdxrState(int period) : ILiveState<LiveBar, double>
{
    private DirectionalState _index = new(period, DirectionalOutput.Adx);
    private Window _window = new(period);
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double index = _index.Next(input);
        if (double.IsNaN(index))
        {
            return double.NaN;
        }

        _window.Add(index);
        _count = Math.Min(_count + 1, period);
        return _count < period ? double.NaN : (index + _window[period - 1]) / 2.0;
    }
}

internal struct DirectionalMoveState(int period, bool down) : ILiveState<LiveBar, double>
{
    private readonly int _lookback = Math.Max(period - 1, 1);
    private LiveBar _previous;
    private double _total;
    private int _count = -1;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double up = input.High - _previous.High;
        double fall = _previous.Low - input.Low;
        double move = Math.Max(down ? fall > up ? fall : 0.0 : up > fall ? up : 0.0, 0.0);
        _previous = input;
        _count = Math.Min(_count + 1, _lookback + 1);
        if (_count == 0)
        {
            return double.NaN;
        }

        _total = period == 1 ? move : _count > _lookback ? _total - (_total / period) + move : _total + move;
        return _count < _lookback ? double.NaN : _total;
    }
}

/// <summary>The acceleration of a stop: where it starts, how it grows, and where it ends.</summary>
internal readonly struct SarPace(double first, double step, double maximum)
{
    public double First { get; } = Math.Min(first, maximum);

    public double After(double factor) => Math.Min(factor + Math.Min(step, maximum), maximum);
}

/// <summary>The stop of a position. When <paramref name="signed"/>, that of a short one is negative.</summary>
internal struct SarState(double start, double offset, SarPace rise, SarPace fall, bool signed) : ILiveState<LiveBar, double>
{
    private LiveBar _previous;
    private double _sar;
    private double _extreme;
    private double _factor;
    private bool _long;
    private int _count;

    public SarState(SarPace pace)
        : this(0.0, 0.0, pace, pace, false)
    {
    }

    public static double Nothing => double.NaN;

    private readonly SarPace Pace => _long ? rise : fall;

    public double Next(LiveBar input)
    {
        LiveBar before = _previous;
        _previous = input;
        if (_count == 0)
        {
            _count = 1;
            return double.NaN;
        }

        if (_count == 1)
        {
            _count = 2;
            double drop = before.Low - input.Low;
            _long = start != 0.0 ? start > 0.0 : !(drop > 0.0 && drop > input.High - before.High);
            (_extreme, _sar) = _long ? (input.High, before.Low) : (input.Low, before.High);
            _sar = start != 0.0 ? Math.Abs(start) : _sar;
            _factor = Pace.First;

            // The first bar is judged against itself, not against the one before.
            before = input;
        }

        double stop = _sar;
        if (_long ? input.Low <= _sar : input.High >= _sar)
        {
            _long = !_long;
            stop = Outside(_extreme, before, input);
            stop += _long ? -(stop * offset) : stop * offset;
            _factor = Pace.First;
            _extreme = _long ? input.High : input.Low;
        }
        else if (_long ? input.High > _extreme : input.Low < _extreme)
        {
            _extreme = _long ? input.High : input.Low;
            _factor = Pace.After(_factor);
        }

        _sar = Outside(stop + (_factor * (_extreme - stop)), before, input);
        return signed && !_long ? -stop : stop;
    }

    // The stop is never inside the last two bars.
    private readonly double Outside(double stop, in LiveBar before, in LiveBar bar)
        => _long ? Math.Min(stop, Math.Min(before.Low, bar.Low)) : Math.Max(stop, Math.Max(before.High, bar.High));
}

/// <summary>A Wilder average of the median price that starts late, read some bars later.</summary>
internal struct LaggedAverage(int period, int late, int lag) : ILiveState<double, double>
{
    private Window _window = new(lag);
    private RmaState _average = new(period);
    private int _skipped;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        if (_skipped < late)
        {
            _skipped++;
            return double.NaN;
        }

        double average = _average.Next(input);
        if (double.IsNaN(average))
        {
            return double.NaN;
        }

        _window.Add(average);
        _count = Math.Min(_count + 1, lag + 1);
        return _count > lag ? _window[lag] : double.NaN;
    }
}

internal struct AlligatorState : ILiveState<LiveBar, (double Jaw, double Teeth, double Lips)>
{
    private LaggedAverage _jaw;
    private LaggedAverage _teeth;
    private LaggedAverage _lips;

    public AlligatorState(int jawPeriod, int teethPeriod, int lipsPeriod)
    {
        // The three averages have their first value at the same bar.
        int longest = Math.Max(jawPeriod, Math.Max(teethPeriod, lipsPeriod));
        _jaw = new LaggedAverage(jawPeriod, longest - jawPeriod, 0);
        _teeth = new LaggedAverage(teethPeriod, longest - teethPeriod, 0);
        _lips = new LaggedAverage(lipsPeriod, longest - lipsPeriod, 0);
    }

    public static (double Jaw, double Teeth, double Lips) Nothing => (double.NaN, double.NaN, double.NaN);

    public (double Jaw, double Teeth, double Lips) Next(LiveBar input)
    {
        double median = input.Median();
        return (_jaw.Next(median), _teeth.Next(median), _lips.Next(median));
    }
}

internal struct GatorState : ILiveState<LiveBar, (double Upper, double Lower)>
{
    private LaggedAverage _jaw;
    private LaggedAverage _teethAbove;
    private LaggedAverage _teethBelow;
    private LaggedAverage _lips;

    public GatorState(int jawPeriod, int jawShift, int teethPeriod, int teethShift, int lipsPeriod, int lipsShift)
    {
        int jawLag = Math.Max(jawShift - teethShift, 0);
        int teethAboveLag = Math.Max(teethShift - jawShift, 0);
        int teethBelowLag = Math.Max(teethShift - lipsShift, 0);
        int lipsLag = Math.Max(lipsShift - teethShift, 0);
        int longest = Math.Max(
            Math.Max(jawPeriod + jawLag, teethPeriod + teethAboveLag),
            Math.Max(teethPeriod + teethBelowLag, lipsPeriod + lipsLag));
        _jaw = new LaggedAverage(jawPeriod, longest - jawPeriod - jawLag, jawLag);
        _teethAbove = new LaggedAverage(teethPeriod, longest - teethPeriod - teethAboveLag, teethAboveLag);
        _teethBelow = new LaggedAverage(teethPeriod, longest - teethPeriod - teethBelowLag, teethBelowLag);
        _lips = new LaggedAverage(lipsPeriod, longest - lipsPeriod - lipsLag, lipsLag);
    }

    public static (double Upper, double Lower) Nothing => (double.NaN, double.NaN);

    public (double Upper, double Lower) Next(LiveBar input)
    {
        double median = input.Median();
        return (Math.Abs(_jaw.Next(median) - _teethAbove.Next(median)), -Math.Abs(_teethBelow.Next(median) - _lips.Next(median)));
    }
}

internal struct AsiState(double limitMove) : ILiveState<LiveBar, double>
{
    private LiveBar _previous;
    private double _total;
    private bool _started;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        LiveBar before = _previous;
        _previous = input;
        if (!_started)
        {
            _started = true;
            return _total;
        }

        double body = before.Close - before.Open;
        double up = Math.Abs(input.High - before.Close);
        double down = Math.Abs(input.Low - before.Close);
        double range = Math.Max(Math.Max(up - (0.5 * down), down - (0.5 * up)), Math.Abs(input.High - input.Low)) + (0.25 * Math.Abs(body));
        double move = input.Close - before.Close + (0.5 * (input.Close - input.Open)) + (0.25 * body);
        return range == 0.0 ? _total : _total += 50.0 * (move / range) * (Math.Max(up, down) / limitMove);
    }
}

internal struct CeState(int period, double multiplier) : ILiveState<LiveBar, (double Long, double Short)>
{
    private DonchianState _extremes = new(period);
    private AverageRangeState _range = new(period);

    public static (double Long, double Short) Nothing => (double.NaN, double.NaN);

    public (double Long, double Short) Next(LiveBar input)
    {
        (double highest, _, double lowest) = _extremes.Next(input);
        double band = multiplier * _range.Next(input);
        return (highest - band, lowest + band);
    }
}

internal struct CkspState(int period, double multiplier, int stopPeriod) : ILiveState<LiveBar, (double High, double Low)>
{
    private CeState _stops = new(period, multiplier);
    private ExtremeState _high = new(stopPeriod, false);
    private ExtremeState _low = new(stopPeriod, true);

    public static (double High, double Low) Nothing => (double.NaN, double.NaN);

    public (double High, double Low) Next(LiveBar input)
    {
        (double high, double low) = _stops.Next(input);
        return (_high.Feed(high), _low.Feed(low));
    }
}

internal struct CviState(int period, int changePeriod) : ILiveState<LiveBar, double>
{
    private EmaState _range = LiveChain.Smooth(period);
    private MomState _change = new(changePeriod, true);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input) => _change.Feed(_range.Next(input.High - input.Low));
}

internal struct EfiState(int period) : ILiveState<LiveBar, double>
{
    private EmaState _average = LiveChain.Smooth(period);
    private double _close = double.NaN;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double force = (input.Close - _close) * input.Volume;
        _close = input.Close;
        return _average.Feed(force);
    }
}

internal struct EriState(int period) : ILiveState<LiveBar, (double Bull, double Bear)>
{
    private EmaState _average = LiveChain.Smooth(period);

    public static (double Bull, double Bear) Nothing => (double.NaN, double.NaN);

    public (double Bull, double Bear) Next(LiveBar input)
    {
        double average = _average.Next(input.Close);
        return (input.High - average, input.Low - average);
    }
}

internal struct FisherState(int period) : ILiveState<LiveBar, (double Fisher, double Trigger)>
{
    private ExtremeState _highest = new(period, false);
    private ExtremeState _lowest = new(period, true);
    private double _smoothed;
    private double _fisher;

    public static (double Fisher, double Trigger) Nothing => (double.NaN, double.NaN);

    public (double Fisher, double Trigger) Next(LiveBar input)
    {
        double price = input.Median();
        double highest = _highest.Next(price);
        double lowest = _lowest.Next(price);
        if (double.IsNaN(highest))
        {
            return Nothing;
        }

        double range = highest - lowest;
        double place = range <= TAFunc.ZeroEpsilon * (Math.Abs(highest) + Math.Abs(lowest)) ? 0.5 : (price - lowest) / range;
        _smoothed = Math.FusedMultiplyAdd(0.67, _smoothed, 0.33 * 2.0 * (place - 0.5));
        _smoothed = _smoothed > 0.99 ? 0.999 : _smoothed < -0.99 ? -0.999 : _smoothed;
        double trigger = _fisher;
        _fisher = Math.FusedMultiplyAdd(0.5, Math.Log((1.0 + _smoothed) / (1.0 - _smoothed)), 0.5 * trigger);
        return (_fisher, trigger);
    }
}

internal struct FramaState(int period) : ILiveState<LiveBar, double>
{
    private readonly int _half = period / 2;
    private DonchianState _extremes = new(period / 2);
    private Window _highest = new(period / 2);
    private Window _lowest = new(period / 2);
    private double _average;
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        (double highest, _, double lowest) = _extremes.Next(input);
        _highest.Add(highest);
        _lowest.Add(lowest);
        double price = input.Median();
        _count = Math.Min(_count + 1, period + 1);
        if (_count <= period)
        {
            _average = price;
            return double.NaN;
        }

        double oldHighest = _highest[_half];
        double oldLowest = _lowest[_half];
        double recent = highest - lowest;
        double old = oldHighest - oldLowest;
        double whole = Math.Max(highest, oldHighest) - Math.Min(lowest, oldLowest);
        double factor = recent > 0.0 && old > 0.0 && recent + old > whole ? Math.Exp(-4.6 / 0.6931471805599453 * Math.Log((recent + old) / whole)) : 1.0;
        return _average = Math.FusedMultiplyAdd(1.0 - factor, _average, factor * price);
    }
}

internal struct HaState() : ILiveState<LiveBar, (double Open, double High, double Low, double Close)>
{
    private double _open = double.NaN;
    private double _close;

    public static (double Open, double High, double Low, double Close) Nothing => (double.NaN, double.NaN, double.NaN, double.NaN);

    public (double Open, double High, double Low, double Close) Next(LiveBar input)
    {
        _open = (double.IsNaN(_open) ? input.Open + input.Close : _open + _close) / 2.0;
        _close = (input.Open + input.High + input.Low + input.Close) / 4.0;
        return (_open, Math.Max(input.High, Math.Max(_open, _close)), Math.Min(input.Low, Math.Min(_open, _close)), _close);
    }
}

internal struct KdjState(int fastPeriod, int kPeriod, int dPeriod) : ILiveState<LiveBar, (double K, double D, double J)>
{
    private FastKState _fast = new(fastPeriod);
    private RmaState _k = new(kPeriod);
    private RmaState _d = new(dPeriod);

    public static (double K, double D, double J) Nothing => (double.NaN, double.NaN, double.NaN);

    public (double K, double D, double J) Next(LiveBar input)
    {
        double k = _k.Feed(_fast.Next(input));
        double d = _d.Feed(k);
        return double.IsNaN(d) ? Nothing : (k, d, (3.0 * k) - (2.0 * d));
    }
}

internal struct KvoState(int fastPeriod, int slowPeriod, int signalPeriod) : ILiveState<LiveBar, (double Value, double Signal)>
{
    private readonly int _lookback = Math.Max(fastPeriod, Math.Max(slowPeriod, signalPeriod));

    // Each average starts at its first value.
    private EmaStage _fast = new(1, LiveChain.Factor(fastPeriod));
    private EmaStage _slow = new(1, LiveChain.Factor(slowPeriod));
    private EmaStage _signal = new(1, LiveChain.Factor(signalPeriod));
    private double _sum;
    private double _range;
    private double _trend = 1.0;
    private double _travelled;
    private int _count = -1;

    public static (double Value, double Signal) Nothing => (double.NaN, double.NaN);

    public (double Value, double Signal) Next(LiveBar input)
    {
        double sum = input.High + input.Low + input.Close;
        double range = input.High - input.Low;
        double trend = _count < 0 ? 1.0 : sum > _sum ? 1.0 : sum < _sum ? -1.0 : _trend;
        _travelled = (_count < 1 || trend != _trend ? _range : _travelled) + range;
        (_sum, _range, _trend) = (sum, range, trend);
        _count = Math.Min(_count + 1, _lookback);
        if (_count == 0)
        {
            return Nothing;
        }

        double force = _travelled == 0.0 ? 0.0 : input.Volume * Math.Abs((2.0 * (range / _travelled)) - 1.0) * 100.0 * trend;
        _fast.Add(force);
        _slow.Add(force);
        double value = _fast.Value - _slow.Value;
        _signal.Add(value);
        return _count < _lookback ? Nothing : (value, _signal.Value);
    }
}

internal struct MacdvState(int fastPeriod, int slowPeriod, int signalPeriod) : ILiveState<LiveBar, (double Macdv, double Signal, double Histogram)>
{
    private EmaState _fast = LiveChain.Smooth(fastPeriod);
    private EmaState _slow = LiveChain.Smooth(slowPeriod);
    private AverageRangeState _range = new(slowPeriod);
    private EmaState _signal = LiveChain.Smooth(signalPeriod);
    private int _count;

    public static (double Macdv, double Signal, double Histogram) Nothing => (double.NaN, double.NaN, double.NaN);

    public (double Macdv, double Signal, double Histogram) Next(LiveBar input)
    {
        // The averages have their first value at the same bar as the range, which needs one more.
        double fast = _count <= slowPeriod - fastPeriod ? double.NaN : _fast.Next(input.Close);
        double slow = _count == 0 ? double.NaN : _slow.Next(input.Close);
        _count = Math.Min(_count + 1, slowPeriod);
        double range = _range.Next(input);
        if (double.IsNaN(range))
        {
            return Nothing;
        }

        double spread = fast - slow;
        double nothing = TAFunc.ZeroEpsilon * Math.Max(Math.Abs(fast), Math.Abs(slow)) * (slowPeriod + 1);
        double value = Math.Abs(spread) <= nothing || range <= nothing || range < TAFunc.SmallestNormal ? 0.0 : spread / range * 100.0;
        double signal = _signal.Next(value);
        return double.IsNaN(signal) ? Nothing : (value, signal, value - signal);
    }
}

internal struct MassiState(int fastPeriod, int slowPeriod) : ILiveState<LiveBar, double>
{
    private EmaState _once = LiveChain.Smooth(fastPeriod);
    private EmaState _twice = LiveChain.Smooth(fastPeriod);
    private SmaState _average = new(slowPeriod);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double once = _once.Next(input.High - input.Low);
        double twice = _twice.Feed(once);
        return _average.Feed(Math.Abs(twice) < TAFunc.SmallestNormal ? 1.0 : once / twice) * slowPeriod;
    }
}

internal struct VolumeIndexState(bool rising) : ILiveState<LiveBar, double>
{
    private double _index = 1000.0;
    private double _close;
    private double _volume;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        // Before the first bar the price is 0, so nothing changes at that one.
        if (_close != 0.0 && (rising ? input.Volume > _volume : input.Volume < _volume))
        {
            double next = _index + ((input.Close - _close) / _close * _index);
            _index = double.IsFinite(next) ? next : _index;
        }

        (_close, _volume) = (input.Close, input.Volume);
        return _index;
    }
}

internal struct PvtState() : ILiveState<LiveBar, double>
{
    private double _total;
    private double _close;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        _total += _close != 0.0 ? (input.Close - _close) / _close * input.Volume : 0.0;
        _close = input.Close;
        return _total;
    }
}

internal struct PsoState(int fastPeriod, int emaPeriod) : ILiveState<LiveBar, double>
{
    private DonchianState _extremes = new(fastPeriod);
    private EmaState _once = LiveChain.Smooth(emaPeriod);
    private EmaState _twice = LiveChain.Smooth(emaPeriod);

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        (double highest, _, double lowest) = _extremes.Next(input);
        double range = highest - lowest;
        double fast = range <= TAFunc.ZeroEpsilon * (Math.Abs(highest) + Math.Abs(lowest)) ? 50.0 : (input.Close - lowest) / range * 100.0;
        return Math.Tanh(0.5 * _twice.Feed(_once.Feed(0.1 * (fast - 50.0))));
    }
}

internal struct SmiState(int period, int fastPeriod, int slowPeriod, int signalPeriod) : ILiveState<LiveBar, (double Smi, double Signal)>
{
    private DonchianState _extremes = new(period);
    private EmaState _distance = LiveChain.Smooth(slowPeriod);
    private EmaState _smoothDistance = LiveChain.Smooth(fastPeriod);
    private EmaState _range = LiveChain.Smooth(slowPeriod);
    private EmaState _smoothRange = LiveChain.Smooth(fastPeriod);
    private EmaState _signal = LiveChain.Smooth(signalPeriod);

    public static (double Smi, double Signal) Nothing => (double.NaN, double.NaN);

    public (double Smi, double Signal) Next(LiveBar input)
    {
        (double highest, _, double lowest) = _extremes.Next(input);
        double distance = _smoothDistance.Feed(_distance.Feed(input.Close - ((highest + lowest) * 0.5)));
        double range = 0.5 * _smoothRange.Feed(_range.Feed(highest - lowest));
        double value = range < TAFunc.SmallestNormal ? 0.0 : 100.0 * distance / range;
        double signal = _signal.Feed(value);
        return double.IsNaN(signal) ? Nothing : (value, signal);
    }
}

internal struct WadState() : ILiveState<LiveBar, double>
{
    private double _total;
    private double _close = double.NaN;

    public static double Nothing => double.NaN;

    public double Next(LiveBar input)
    {
        double close = _close;
        _close = input.Close;
        return _total += input.Close > close ? input.Close - Math.Min(close, input.Low) : input.Close < close ? input.Close - Math.Max(close, input.High) : 0.0;
    }
}

internal struct WaveTrendState(int channelPeriod, int averagePeriod, int signalPeriod) : ILiveState<LiveBar, (double Wave, double Signal)>
{
    private EmaState _average = LiveChain.Smooth(channelPeriod);
    private EmaState _distance = LiveChain.Smooth(channelPeriod);
    private EmaState _wave = LiveChain.Smooth(averagePeriod);
    private SmaState _signal = new(signalPeriod);
    private double _lastPrice;
    private double _lastAverage = double.NaN;

    public static (double Wave, double Signal) Nothing => (double.NaN, double.NaN);

    public (double Wave, double Signal) Next(LiveBar input)
    {
        double price = input.Typical();
        double average = _average.Next(price);

        // On a flat market the average stops one rounding away from the price.
        double gap = price == _lastPrice && average == _lastAverage ? 0.0 : price - average;
        (_lastPrice, _lastAverage) = (price, average);
        double distance = 0.015 * _distance.Feed(Math.Abs(gap));
        double wave = _wave.Feed(double.IsNaN(distance) ? double.NaN : distance > 0.0 ? gap / distance : 0.0);
        double signal = _signal.Feed(wave);
        return double.IsNaN(signal) ? Nothing : (wave, signal);
    }
}

internal struct FractalState(int leftBars, int rightBars) : ILiveState<LiveBar, (int High, int Low)>
{
    private Window _high = new(leftBars + rightBars);
    private Window _low = new(leftBars + rightBars);
    private int _count = -1;

    public static (int High, int Low) Nothing => (0, 0);

    public (int High, int Low) Next(LiveBar input)
    {
        _high.Add(input.High);
        _low.Add(input.Low);
        _count = Math.Min(_count + 1, leftBars + rightBars);
        if (_count < leftBars + rightBars)
        {
            return Nothing;
        }

        bool highest = true;
        bool lowest = true;
        for (int i = 0; i <= leftBars + rightBars; i++)
        {
            highest &= i == rightBars || _high[i] < _high[rightBars];
            lowest &= i == rightBars || _low[i] > _low[rightBars];
        }

        return (highest ? 100 : 0, lowest ? 100 : 0);
    }
}
