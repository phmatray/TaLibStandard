#### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md 'Atypical\.TechnicalAnalysis\.Candles')
### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md#TechnicalAnalysis.Candles 'TechnicalAnalysis\.Candles').[PricePatterns](PricePatterns.md 'TechnicalAnalysis\.Candles\.PricePatterns')

## PricePatterns\.CdlMorningDojiStar Method

| Overloads | |
| :--- | :--- |
| [CdlMorningDojiStar\(this Prices\)](PricePatterns.CdlMorningDojiStar.md#TechnicalAnalysis.Candles.PricePatterns.CdlMorningDojiStar(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlMorningDojiStar\(this TechnicalAnalysis\.Common\.Prices\)') | Morning Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlMorningDojiStar\. |
| [CdlMorningDojiStar\(this Prices, double\)](PricePatterns.CdlMorningDojiStar.md#TechnicalAnalysis.Candles.PricePatterns.CdlMorningDojiStar(thisTechnicalAnalysis.Common.Prices,double) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlMorningDojiStar\(this TechnicalAnalysis\.Common\.Prices, double\)') | Morning Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlMorningDojiStar\. |

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlMorningDojiStar(thisTechnicalAnalysis.Common.Prices)'></a>

## PricePatterns\.CdlMorningDojiStar\(this Prices\) Method

Morning Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlMorningDojiStar\.

```csharp
public static int[] CdlMorningDojiStar(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlMorningDojiStar(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlMorningDojiStar(thisTechnicalAnalysis.Common.Prices,double)'></a>

## PricePatterns\.CdlMorningDojiStar\(this Prices, double\) Method

Morning Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlMorningDojiStar\.

```csharp
public static int[] CdlMorningDojiStar(this TechnicalAnalysis.Common.Prices prices, double penetration);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlMorningDojiStar(thisTechnicalAnalysis.Common.Prices,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlMorningDojiStar(thisTechnicalAnalysis.Common.Prices,double).penetration'></a>

`penetration` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

How far the last bar must go into the body of the first one, as a fraction of it\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.