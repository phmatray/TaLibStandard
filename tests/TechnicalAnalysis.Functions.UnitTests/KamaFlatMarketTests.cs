// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions.UnitTests;

public class KamaFlatMarketTests
{
    [Fact]
    public void KamaStaysWithinThePricesWhenTheyStopMoving()
    {
        Random random = new(1);
        for (int run = 0; run < 200; run++)
        {
            // Prices that move, then rest at one of two levels.
            double[] close = [.. Enumerable.Range(0, 120).Select(bar => bar % 40 < 20 ? 100 * random.NextDouble() : bar < 60 ? 0.1 : 99.7)];

            double[] average = TAMath.Kama(close, 3).Real[..^3];

            average.ShouldAllBe(value => value >= close.Min() - 1e-9 && value <= close.Max() + 1e-9);
            average[^1].ShouldBe(TAMath.Kama(close[60..], 3).Real[56], 1e-6);
        }
    }
}
