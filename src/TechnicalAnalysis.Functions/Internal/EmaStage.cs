// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions;

/// <summary>An exponential average fed one value at a time, for averages of averages: no buffer between them.</summary>
internal struct EmaStage(int seedBars, double factor)
{
    private readonly double _k = factor;
    private readonly double _beta = 1.0 - factor;
    private int _count;

    /// <summary>The stage of a function on a whole series, whose seed follows <c>TACore.Globals.Compatibility</c>.</summary>
    public EmaStage(int period)
        : this(TACore.Globals.Compatibility == Compatibility.Default ? period : 1, 2.0 / (period + 1))
    {
    }

    /// <summary>The average, once as many values as the seed takes have been added.</summary>
    public double Value { get; private set; }

    public void Add(double value)
    {
        if (_count >= seedBars)
        {
            Value = Math.FusedMultiplyAdd(_beta, Value, _k * value);
            return;
        }

        _count++;
        Value += value;
        Value = _count == seedBars ? Value / seedBars : Value;
    }
}
