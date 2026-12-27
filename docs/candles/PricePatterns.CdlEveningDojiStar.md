#### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md 'Atypical\.TechnicalAnalysis\.Candles')
### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md#TechnicalAnalysis.Candles 'TechnicalAnalysis\.Candles').[PricePatterns](PricePatterns.md 'TechnicalAnalysis\.Candles\.PricePatterns')

## PricePatterns\.CdlEveningDojiStar Method

| Overloads | |
| :--- | :--- |
| [CdlEveningDojiStar\(this Prices\)](PricePatterns.CdlEveningDojiStar.md#TechnicalAnalysis.Candles.PricePatterns.CdlEveningDojiStar(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlEveningDojiStar\(this TechnicalAnalysis\.Common\.Prices\)') | Evening Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningDojiStar\. |
| [CdlEveningDojiStar\(this Prices, double\)](PricePatterns.CdlEveningDojiStar.md#TechnicalAnalysis.Candles.PricePatterns.CdlEveningDojiStar(thisTechnicalAnalysis.Common.Prices,double) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlEveningDojiStar\(this TechnicalAnalysis\.Common\.Prices, double\)') | Evening Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningDojiStar\. |

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningDojiStar(thisTechnicalAnalysis.Common.Prices)'></a>

## PricePatterns\.CdlEveningDojiStar\(this Prices\) Method

Evening Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningDojiStar\.

```csharp
public static int[] CdlEveningDojiStar(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningDojiStar(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningDojiStar(thisTechnicalAnalysis.Common.Prices,double)'></a>

## PricePatterns\.CdlEveningDojiStar\(this Prices, double\) Method

Evening Doji Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningDojiStar\.

```csharp
public static int[] CdlEveningDojiStar(this TechnicalAnalysis.Common.Prices prices, double penetration);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningDojiStar(thisTechnicalAnalysis.Common.Prices,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningDojiStar(thisTechnicalAnalysis.Common.Prices,double).penetration'></a>

`penetration` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

How far the last bar must go into the body of the first one, as a fraction of it\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.