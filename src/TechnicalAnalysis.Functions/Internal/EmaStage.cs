// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>An exponential average fed one value at a time, for averages of averages: no buffer between them.</summary>
internal struct EmaStage(int period, double factor)
{
    private readonly double _k = factor;
    private readonly double _beta = 1.0 - factor;
    private readonly int _seedBars = TACore.Globals.Compatibility == Compatibility.Default ? period : 1;
    private int _count;

    public EmaStage(int period)
        : this(period, 2.0 / (period + 1))
    {
    }

    /// <summary>The average, once as many values as the seed takes have been added.</summary>
    public double Value { get; private set; }

    public void Add(double value)
    {
        if (_count >= _seedBars)
        {
            Value = Math.FusedMultiplyAdd(_beta, Value, _k * value);
            return;
        }

        _count++;
        Value += value;
        Value = _count == _seedBars ? Value / _seedBars : Value;
    }
}
