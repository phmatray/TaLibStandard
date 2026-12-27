// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions.UnitTests;

public class BollingerBandsAlignmentTests
{
    public static TheoryData<MAType> Types => [.. Enum.GetValues<MAType>()];

    [Theory]
    [MemberData(nameof(Types))]
    public void TheMiddleBandIsTheMovingAverageOfItsBar(MAType type)
    {
        double[] close = [.. Enumerable.Range(0, 400).Select(i => 100 + (10 * Math.Sin(i / 7d)) + (i % 5))];

        BollingerBandsResult bands = TAMath.BollingerBands(close, 50, 2, 2, type);
        MovingAverageResult average = TAMath.MovingAverage(close, 50, type);

        double[] middle = bands.Align(bands.RealMiddleBand);
        middle[^1].ShouldBe(average.Align(average.Real)[^1], 1e-9);
        middle.Count(double.IsNaN).ShouldBe(TAFunc.BollingerBandsLookback(50, type));
    }
}
