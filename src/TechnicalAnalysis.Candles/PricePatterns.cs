// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

namespace TechnicalAnalysis.Candles;

/// <summary>
/// The candlestick patterns of <see cref="TACandle"/> on <see cref="Prices"/>: one value for each bar, 0 where there is no pattern.
/// </summary>
public static class PricePatterns
{
    /// <summary>Two Crows, for each bar. See <see cref="TACandle"/>.Cdl2Crows.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] Cdl2Crows(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.Cdl2Crows(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Three Black Crows, for each bar. See <see cref="TACandle"/>.Cdl3BlackCrows.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] Cdl3BlackCrows(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.Cdl3BlackCrows(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Three Inside Up/Down, for each bar. See <see cref="TACandle"/>.Cdl3Inside.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] Cdl3Inside(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.Cdl3Inside(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Three-Line Strike, for each bar. See <see cref="TACandle"/>.Cdl3LineStrike.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] Cdl3LineStrike(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.Cdl3LineStrike(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Three Outside Up/Down, for each bar. See <see cref="TACandle"/>.Cdl3Outside.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] Cdl3Outside(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.Cdl3Outside(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Three Stars In The South, for each bar. See <see cref="TACandle"/>.Cdl3StarsInSouth.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] Cdl3StarsInSouth(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.Cdl3StarsInSouth(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Three Advancing White Soldiers, for each bar. See <see cref="TACandle"/>.Cdl3WhiteSoldiers.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] Cdl3WhiteSoldiers(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.Cdl3WhiteSoldiers(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Abandoned Baby, for each bar. See <see cref="TACandle"/>.CdlAbandonedBaby.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlAbandonedBaby(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlAbandonedBaby(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Abandoned Baby, for each bar. See <see cref="TACandle"/>.CdlAbandonedBaby.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="penetration">How far the last bar must go into the body of the first one, as a fraction of it.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlAbandonedBaby(this Prices prices, double penetration)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlAbandonedBaby(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, penetration));
        return result.Align(result.Integers);
    }

    /// <summary>Advance Block, for each bar. See <see cref="TACandle"/>.CdlAdvanceBlock.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlAdvanceBlock(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlAdvanceBlock(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Belt Hold, for each bar. See <see cref="TACandle"/>.CdlBeltHold.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlBeltHold(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlBeltHold(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Breakaway, for each bar. See <see cref="TACandle"/>.CdlBreakaway.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlBreakaway(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlBreakaway(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Closing Marubozu, for each bar. See <see cref="TACandle"/>.CdlClosingMarubozu.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlClosingMarubozu(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlClosingMarubozu(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Concealing Baby Swallow, for each bar. See <see cref="TACandle"/>.CdlConcealBabySwallow.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlConcealBabySwallow(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlConcealBabySwallow(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Counterattack, for each bar. See <see cref="TACandle"/>.CdlCounterAttack.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlCounterAttack(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlCounterAttack(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Dark Cloud Cover, for each bar. See <see cref="TACandle"/>.CdlDarkCloudCover.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlDarkCloudCover(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlDarkCloudCover(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Dark Cloud Cover, for each bar. See <see cref="TACandle"/>.CdlDarkCloudCover.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="penetration">How far the last bar must go into the body of the first one, as a fraction of it.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlDarkCloudCover(this Prices prices, double penetration)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlDarkCloudCover(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, penetration));
        return result.Align(result.Integers);
    }

    /// <summary>Doji, for each bar. See <see cref="TACandle"/>.CdlDoji.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlDoji(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlDoji(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Doji Star, for each bar. See <see cref="TACandle"/>.CdlDojiStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlDojiStar(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlDojiStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Dragonfly Doji, for each bar. See <see cref="TACandle"/>.CdlDragonflyDoji.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlDragonflyDoji(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlDragonflyDoji(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Engulfing, for each bar. See <see cref="TACandle"/>.CdlEngulfing.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlEngulfing(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlEngulfing(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Evening Doji Star, for each bar. See <see cref="TACandle"/>.CdlEveningDojiStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlEveningDojiStar(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlEveningDojiStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Evening Doji Star, for each bar. See <see cref="TACandle"/>.CdlEveningDojiStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="penetration">How far the last bar must go into the body of the first one, as a fraction of it.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlEveningDojiStar(this Prices prices, double penetration)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlEveningDojiStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, penetration));
        return result.Align(result.Integers);
    }

    /// <summary>Evening Star, for each bar. See <see cref="TACandle"/>.CdlEveningStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlEveningStar(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlEveningStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Evening Star, for each bar. See <see cref="TACandle"/>.CdlEveningStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="penetration">How far the last bar must go into the body of the first one, as a fraction of it.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlEveningStar(this Prices prices, double penetration)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlEveningStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, penetration));
        return result.Align(result.Integers);
    }

    /// <summary>Side-by-Side White Lines, for each bar. See <see cref="TACandle"/>.CdlGapSideSideWhite.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlGapSideSideWhite(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlGapSideSideWhite(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Gravestone Doji, for each bar. See <see cref="TACandle"/>.CdlGravestoneDoji.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlGravestoneDoji(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlGravestoneDoji(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Hammer, for each bar. See <see cref="TACandle"/>.CdlHammer.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHammer(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHammer(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Hanging Man, for each bar. See <see cref="TACandle"/>.CdlHangingMan.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHangingMan(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHangingMan(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Harami, for each bar. See <see cref="TACandle"/>.CdlHarami.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHarami(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHarami(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Harami Cross, for each bar. See <see cref="TACandle"/>.CdlHaramiCross.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHaramiCross(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHaramiCross(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>High-Wave Candle, for each bar. See <see cref="TACandle"/>.CdlHighWave.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHighWave(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHighWave(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Hikkake, for each bar. See <see cref="TACandle"/>.CdlHikkake.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHikkake(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHikkake(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Modified Hikkake, for each bar. See <see cref="TACandle"/>.CdlHikkakeMod.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHikkakeMod(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHikkakeMod(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Homing Pigeon, for each bar. See <see cref="TACandle"/>.CdlHomingPigeon.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlHomingPigeon(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlHomingPigeon(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Identical Three Crows, for each bar. See <see cref="TACandle"/>.CdlIdentical3Crows.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlIdentical3Crows(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlIdentical3Crows(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>In-Neck, for each bar. See <see cref="TACandle"/>.CdlInNeck.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlInNeck(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlInNeck(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Inverted Hammer, for each bar. See <see cref="TACandle"/>.CdlInvertedHammer.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlInvertedHammer(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlInvertedHammer(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Kicking, for each bar. See <see cref="TACandle"/>.CdlKicking.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlKicking(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlKicking(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Kicking by Length, for each bar. See <see cref="TACandle"/>.CdlKickingByLength.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlKickingByLength(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlKickingByLength(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Ladder Bottom, for each bar. See <see cref="TACandle"/>.CdlLadderBottom.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlLadderBottom(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlLadderBottom(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Long Legged Doji, for each bar. See <see cref="TACandle"/>.CdlLongLeggedDoji.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlLongLeggedDoji(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlLongLeggedDoji(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Long Line Candle, for each bar. See <see cref="TACandle"/>.CdlLongLine.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlLongLine(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlLongLine(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Marubozu, for each bar. See <see cref="TACandle"/>.CdlMarubozu.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMarubozu(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMarubozu(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Mat Hold, for each bar. See <see cref="TACandle"/>.CdlMatHold.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMatHold(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMatHold(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Mat Hold, for each bar. See <see cref="TACandle"/>.CdlMatHold.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="penetration">How far the last bar must go into the body of the first one, as a fraction of it.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMatHold(this Prices prices, double penetration)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMatHold(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, penetration));
        return result.Align(result.Integers);
    }

    /// <summary>Matching Low, for each bar. See <see cref="TACandle"/>.CdlMatchingLow.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMatchingLow(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMatchingLow(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Morning Doji Star, for each bar. See <see cref="TACandle"/>.CdlMorningDojiStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMorningDojiStar(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMorningDojiStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Morning Doji Star, for each bar. See <see cref="TACandle"/>.CdlMorningDojiStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="penetration">How far the last bar must go into the body of the first one, as a fraction of it.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMorningDojiStar(this Prices prices, double penetration)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMorningDojiStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, penetration));
        return result.Align(result.Integers);
    }

    /// <summary>Morning Star, for each bar. See <see cref="TACandle"/>.CdlMorningStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMorningStar(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMorningStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Morning Star, for each bar. See <see cref="TACandle"/>.CdlMorningStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <param name="penetration">How far the last bar must go into the body of the first one, as a fraction of it.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlMorningStar(this Prices prices, double penetration)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlMorningStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close, penetration));
        return result.Align(result.Integers);
    }

    /// <summary>On-Neck, for each bar. See <see cref="TACandle"/>.CdlOnNeck.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlOnNeck(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlOnNeck(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Piercing, for each bar. See <see cref="TACandle"/>.CdlPiercing.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlPiercing(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlPiercing(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Rickshaw Man, for each bar. See <see cref="TACandle"/>.CdlRickshawMan.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlRickshawMan(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlRickshawMan(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Rising/Falling Three Methods, for each bar. See <see cref="TACandle"/>.CdlRiseFall3Methods.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlRiseFall3Methods(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlRiseFall3Methods(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Separating Lines, for each bar. See <see cref="TACandle"/>.CdlSeparatingLines.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlSeparatingLines(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlSeparatingLines(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Shooting Star, for each bar. See <see cref="TACandle"/>.CdlShootingStar.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlShootingStar(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlShootingStar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Short Line Candle, for each bar. See <see cref="TACandle"/>.CdlShortLine.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlShortLine(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlShortLine(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Spinning Top, for each bar. See <see cref="TACandle"/>.CdlSpinningTop.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlSpinningTop(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlSpinningTop(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Stalled, for each bar. See <see cref="TACandle"/>.CdlStalledPattern.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlStalledPattern(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlStalledPattern(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Stick Sandwich, for each bar. See <see cref="TACandle"/>.CdlStickSandwich.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlStickSandwich(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlStickSandwich(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Takuri, for each bar. See <see cref="TACandle"/>.CdlTakuri.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlTakuri(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlTakuri(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Tasuki Gap, for each bar. See <see cref="TACandle"/>.CdlTasukiGap.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlTasukiGap(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlTasukiGap(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Thrusting, for each bar. See <see cref="TACandle"/>.CdlThrusting.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlThrusting(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlThrusting(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Tristar, for each bar. See <see cref="TACandle"/>.CdlTristar.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlTristar(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlTristar(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Unique 3 River, for each bar. See <see cref="TACandle"/>.CdlUnique3River.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlUnique3River(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlUnique3River(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Upside Gap Two Crows, for each bar. See <see cref="TACandle"/>.CdlUpsideGap2Crows.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlUpsideGap2Crows(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlUpsideGap2Crows(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    /// <summary>Upside/Downside Gap Three Methods, for each bar. See <see cref="TACandle"/>.CdlXSideGap3Methods.</summary>
    /// <param name="prices">The bars.</param>
    /// <returns>One value for each bar.</returns>
    public static int[] CdlXSideGap3Methods(this Prices prices)
    {
        CandleIndicatorResult result = Checked(TACandle.CdlXSideGap3Methods(0, prices.Count - 1, prices.Open, prices.High, prices.Low, prices.Close));
        return result.Align(result.Integers);
    }

    private static T Checked<T>(T result)
        where T : IndicatorResult
        => result.RetCode == RetCode.Success ? result : throw new ArgumentException($"The calculation is not possible: {result.RetCode}.");
}
