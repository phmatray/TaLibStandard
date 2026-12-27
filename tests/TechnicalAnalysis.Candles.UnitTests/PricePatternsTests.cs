// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Reflection;
using TechnicalAnalysis.Common;

namespace TechnicalAnalysis.Candles.UnitTests;

public class PricePatternsTests
{
    public static TheoryData<string> Patterns
        => [.. typeof(TACandle).GetMethods(BindingFlags.Public | BindingFlags.Static).Select(method => method.Name).Distinct()];

    [Theory]
    [MemberData(nameof(Patterns))]
    public void EachPattern_OnPrices_GivesTheValuesOfTheArrays(string name)
    {
        Prices prices = Market(3000);
        double[][] arrays = [prices.Open, prices.High, prices.Low, prices.Close];
        foreach (MethodInfo onArrays in typeof(TACandle).GetMethods().Where(method => method.Name == name))
        {
            object[] options = onArrays.GetParameters().Length == 7 ? [0.4] : [];
            CandleIndicatorResult expected = (CandleIndicatorResult)onArrays.MakeGenericMethod(typeof(double)).Invoke(null, [0, 2999, .. arrays, .. options])!;

            int[] actual = (int[])typeof(PricePatterns).GetMethods()
                .Single(method => method.Name == name && method.GetParameters().Length == options.Length + 1)
                .Invoke(null, [prices, .. options])!;

            actual.Length.ShouldBe(3000);
            actual.Take(expected.BegIdx).ShouldAllBe(value => value == 0);
            actual.Skip(expected.BegIdx).ShouldBe(expected.Integers.Take(expected.NBElement));
        }
    }

    private static Prices Market(int count)
    {
        Random random = new(7);
        double[] open = new double[count], high = new double[count], low = new double[count], close = new double[count];
        double price = 100;
        for (int i = 0; i < count; i++)
        {
            open[i] = Math.Round(price, 1);
            price *= 1 + ((random.NextDouble() - 0.5) * 0.02);
            close[i] = Math.Round(price, 1);
            high[i] = Math.Max(open[i], close[i]) + (random.Next(4) / 10.0);
            low[i] = Math.Min(open[i], close[i]) - (random.Next(4) / 10.0);
        }

        return new Prices(open, high, low, close);
    }
}
