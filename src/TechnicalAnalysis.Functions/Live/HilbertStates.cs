// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>The Hilbert transform of Ehlers: the dominant cycle, measured on a price smoothed over 4 bars.</summary>
/// <param name="wait">The number of bars read before the transform starts.</param>
internal struct HilbertStage(int wait)
{
    private Window _prices = new(4);
    private Window _detrended = new(3);
    private HilbertFilter _detrend = new();
    private HilbertFilter _quadrature = new();
    private HilbertFilter _leadInPhase = new();
    private HilbertFilter _leadQuadrature = new();
    private double _sum;
    private double _weighted;
    private double _i2;
    private double _q2;
    private double _re;
    private double _im;
    private double _rawPeriod;
    private int _count;

    /// <summary>In degrees for one radian.</summary>
    public static double Degrees { get; } = 45.0 / Math.Atan(1.0);

    public double Smoothed { get; private set; }

    public double InPhase { get; private set; }

    public double Quadrature { get; private set; }

    public double Period { get; private set; }

    /// <summary>The number of bars in the dominant cycle.</summary>
    public readonly int Bars => (int)(Period + 0.5);

    /// <summary>Reads a price.</summary>
    /// <returns>Whether the transform has started.</returns>
    public bool Add(double price)
    {
        // Running sums, in the order of TA-Lib: on a flat market the phase is that of the rounding.
        _prices.Add(price);
        _sum += price;
        _sum -= _prices[4];
        _weighted += price * Math.Min(_count + 1, 4);
        Smoothed = _weighted * 0.1;
        _weighted -= _count > 2 ? _sum : 0.0;
        if (_count < wait)
        {
            _count++;
            return false;
        }

        double scale = (0.075 * _rawPeriod) + 0.54;
        _detrended.Add(_detrend.Next(Smoothed, scale));
        InPhase = _detrended[3];
        Quadrature = _quadrature.Next(_detrended[0], scale);
        double leadInPhase = _leadInPhase.Next(InPhase, scale);
        double leadQuadrature = _leadQuadrature.Next(Quadrature, scale);
        double q2 = (0.2 * (Quadrature + leadInPhase)) + (0.8 * _q2);
        double i2 = (0.2 * (InPhase - leadQuadrature)) + (0.8 * _i2);
        _re = (0.2 * ((i2 * _i2) + (q2 * _q2))) + (0.8 * _re);
        _im = (0.2 * ((i2 * _q2) - (q2 * _i2))) + (0.8 * _im);
        (_i2, _q2) = (i2, q2);

        double before = _rawPeriod;
        double period = _im != 0.0 && _re != 0.0 ? 360.0 / (Math.Atan(_im / _re) * Degrees) : before;
        period = Math.Max(Math.Min(period, 1.5 * before), 0.67 * before);
        _rawPeriod = (0.2 * Math.Clamp(period, 6.0, 50.0)) + (0.8 * before);
        Period = (0.33 * _rawPeriod) + (0.67 * Period);
        return true;
    }
}

internal struct HilbertFilter()
{
    private Window _inputs = new(6);

    public double Next(double input, double scale)
    {
        const double A = HilbertTransformConstants.A;
        const double B = HilbertTransformConstants.B;
        _inputs.Add(input);
        return ((A * input) - (A * _inputs[6]) - (B * _inputs[4]) + (B * _inputs[2])) * scale;
    }
}

/// <summary>The phase of the dominant cycle, in degrees.</summary>
internal struct CyclePhase()
{
    private Window _smoothed = new(49);

    public double Value { get; private set; }

    public void Add(in HilbertStage cycle)
    {
        _smoothed.Add(cycle.Smoothed);
        int bars = cycle.Bars;
        double real = 0.0;
        double imaginary = 0.0;
        for (int i = 0; i < bars; i++)
        {
            double angle = i * (Math.Atan(1.0) * 8.0) / bars;
            real += Math.Sin(angle) * _smoothed[i];
            imaginary += Math.Cos(angle) * _smoothed[i];
        }

        double phase = imaginary != 0.0 ? Math.Atan(real / imaginary) * HilbertStage.Degrees : Value + (90.0 * Math.Sign(real));
        phase += 90.0;
        phase += 360.0 / cycle.Period;
        phase += imaginary < 0.0 ? 180.0 : 0.0;
        Value = phase > 315.0 ? phase - 360.0 : phase;
    }

    public static (double Sine, double LeadSine) Sine(double phase)
        => (Math.Sin(phase * (1.0 / HilbertStage.Degrees)), Math.Sin((phase + 45.0) * (1.0 / HilbertStage.Degrees)));
}

/// <summary>The mean price over the dominant cycle, smoothed over 4 bars.</summary>
internal struct CycleTrend()
{
    private Window _prices = new(49);
    private double _mean1;
    private double _mean2;
    private double _mean3;

    public void Read(double price) => _prices.Add(price);

    public double Next(int bars)
    {
        double mean = 0.0;
        for (int i = 0; i < bars; i++)
        {
            mean += _prices[i];
        }

        mean /= Math.Max(bars, 1);
        double trend = ((4.0 * mean) + (3.0 * _mean1) + (2.0 * _mean2) + _mean3) / 10.0;
        (_mean3, _mean2, _mean1) = (_mean2, _mean1, mean);
        return trend;
    }
}

internal struct HtDcPeriodState() : ILiveState<double, double>
{
    private HilbertStage _cycle = new(12);
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _ = _cycle.Add(input);
        return _count < 32 && _count++ < 32 ? double.NaN : _cycle.Period;
    }
}

internal struct HtPhasorState() : ILiveState<double, (double InPhase, double Quadrature)>
{
    private HilbertStage _cycle = new(12);
    private int _count;

    public static (double InPhase, double Quadrature) Nothing => (double.NaN, double.NaN);

    public (double InPhase, double Quadrature) Next(double input)
    {
        _ = _cycle.Add(input);
        return _count < 32 && _count++ < 32 ? Nothing : (_cycle.InPhase, _cycle.Quadrature);
    }
}

internal struct MamaState(double fastLimit, double slowLimit) : ILiveState<double, (double Mama, double Fama)>
{
    private HilbertStage _cycle = new(12);
    private double _phase;
    private double _mama;
    private double _fama;
    private int _count;

    public static (double Mama, double Fama) Nothing => (double.NaN, double.NaN);

    public (double Mama, double Fama) Next(double input)
    {
        if (_cycle.Add(input))
        {
            double phase = _cycle.InPhase != 0.0 ? Math.Atan(_cycle.Quadrature / _cycle.InPhase) * HilbertStage.Degrees : 0.0;
            double change = _phase - phase;
            _phase = phase;
            double factor = change > 1.0 ? Math.Max(fastLimit / change, slowLimit) : fastLimit;
            _mama = (factor * input) + ((1.0 - factor) * _mama);
            factor *= 0.5;
            _fama = (factor * _mama) + ((1.0 - factor) * _fama);
        }

        return _count < 32 && _count++ < 32 ? Nothing : (_mama, _fama);
    }
}

internal struct HtDcPhaseState() : ILiveState<double, double>
{
    private HilbertStage _cycle = new(37);
    private CyclePhase _phase = new();
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        if (_cycle.Add(input))
        {
            _phase.Add(_cycle);
        }

        return _count < 63 && _count++ < 63 ? double.NaN : _phase.Value;
    }
}

internal struct HtSineState() : ILiveState<double, (double Sine, double LeadSine)>
{
    private HtDcPhaseState _phase = new();

    public static (double Sine, double LeadSine) Nothing => (double.NaN, double.NaN);

    public (double Sine, double LeadSine) Next(double input)
        => CyclePhase.Sine(_phase.Next(input));
}

internal struct HtTrendlineState() : ILiveState<double, double>
{
    private HilbertStage _cycle = new(37);
    private CycleTrend _trend = new();
    private int _count;

    public static double Nothing => double.NaN;

    public double Next(double input)
    {
        _trend.Read(input);
        double trend = _cycle.Add(input) ? _trend.Next(_cycle.Bars) : double.NaN;
        return _count < 63 && _count++ < 63 ? double.NaN : trend;
    }
}

internal struct HtTrendModeState() : ILiveState<double, int>
{
    private HilbertStage _cycle = new(37);
    private CyclePhase _phase = new();
    private CycleTrend _trend = new();
    private double _sine;
    private double _leadSine;
    private int _bars;
    private int _count;

    public static int Nothing => 0;

    public int Next(double input)
    {
        _trend.Read(input);
        if (!_cycle.Add(input))
        {
            _count++;
            return 0;
        }

        double turned = -_phase.Value;
        _phase.Add(_cycle);
        turned += _phase.Value;
        (double sine, double leadSine) = CyclePhase.Sine(_phase.Value);
        bool crossed = (sine > leadSine && _sine <= _leadSine) || (sine < leadSine && _sine >= _leadSine);
        (_sine, _leadSine) = (sine, leadSine);

        // A cycle: the sines have just crossed, or the phase turns at the speed of the cycle.
        _bars = crossed ? 1 : Math.Min(_bars + 1, 50);
        bool cycle = crossed || _bars < 0.5 * _cycle.Period
            || (turned > 0.67 * 360.0 / _cycle.Period && turned < 1.5 * 360.0 / _cycle.Period);

        // Unless the price is far from its trend.
        double trend = _trend.Next(_cycle.Bars);
        bool far = trend != 0.0 && Math.Abs((_cycle.Smoothed - trend) / trend) >= 0.015;
        bool early = _count < 63;
        _count = Math.Min(_count + 1, 63);
        return early || (cycle && !far) ? 0 : 1;
    }
}
