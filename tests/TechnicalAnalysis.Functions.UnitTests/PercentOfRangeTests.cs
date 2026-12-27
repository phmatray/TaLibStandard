// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Functions.UnitTests;

public class PercentOfRangeTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(1e-13)]
    public void ACloseAtTheHighIsExactlyOneHundred(double unit)
    {
        Random random = new(1);
        double[] low = [.. Enumerable.Range(0, 300).Select(_ => random.NextDouble() * unit)];
        double[] high = [.. low.Select((value, bar) => (2 + bar) * unit)];

        TAMath.StochF(low.Length - 200, low.Length - 1, high, low, high, 5, 1).FastK.ShouldAllBe(k => k == 100);
        TAMath.Stoch(low.Length - 200, low.Length - 1, high, low, high, 5, 1, slowDPeriod: 1).SlowK.ShouldAllBe(k => k == 100);
        double[] falling = [.. high.Select(value => -value)];
        TAMath.WillR(low.Length - 200, low.Length - 1, low, falling, falling, 5).Real.ShouldAllBe(r => r == -100);
    }
}
