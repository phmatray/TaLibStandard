// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions.UnitTests;

public class MovingAverageTypeTests
{
    private static readonly double[] s_close = [.. Enumerable.Range(0, 200).Select(i => 100 + (10 * Math.Sin(i / 7d)) + (i % 5))];

    public static TheoryData<MAType, double[]> Types => new()
    {
        { MAType.Hma, TAMath.Hma(s_close, 20).Real },
        { MAType.Zlema, TAMath.Zlema(s_close, 20).Real },
        { MAType.Rma, TAMath.Rma(s_close, 20).Real },
        // As in TA-Lib, the momentum of this one runs over three quarters of the period.
        { MAType.Vidya, TAMath.Vidya(s_close, 20, 15).Real },
        { MAType.Alma, TAMath.Alma(s_close, 20).Real },
        { MAType.Ssf, TAMath.Ssf(s_close, 20).Real }
    };

    [Theory]
    [MemberData(nameof(Types))]
    public void ATypeIsTheFunctionOfItsName(MAType type, double[] expected)
        => TAMath.MovingAverage(s_close, 20, type).Real.ShouldBe(expected);
}
