#### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md 'Atypical\.TechnicalAnalysis\.Candles')
### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md#TechnicalAnalysis.Candles 'TechnicalAnalysis\.Candles').[PricePatterns](PricePatterns.md 'TechnicalAnalysis\.Candles\.PricePatterns')

## PricePatterns\.CdlEveningStar Method

| Overloads | |
| :--- | :--- |
| [CdlEveningStar\(this Prices\)](PricePatterns.CdlEveningStar.md#TechnicalAnalysis.Candles.PricePatterns.CdlEveningStar(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlEveningStar\(this TechnicalAnalysis\.Common\.Prices\)') | Evening Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningStar\. |
| [CdlEveningStar\(this Prices, double\)](PricePatterns.CdlEveningStar.md#TechnicalAnalysis.Candles.PricePatterns.CdlEveningStar(thisTechnicalAnalysis.Common.Prices,double) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlEveningStar\(this TechnicalAnalysis\.Common\.Prices, double\)') | Evening Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningStar\. |

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningStar(thisTechnicalAnalysis.Common.Prices)'></a>

## PricePatterns\.CdlEveningStar\(this Prices\) Method

Evening Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningStar\.

```csharp
public static int[] CdlEveningStar(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningStar(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningStar(thisTechnicalAnalysis.Common.Prices,double)'></a>

## PricePatterns\.CdlEveningStar\(this Prices, double\) Method

Evening Star, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlEveningStar\.

```csharp
public static int[] CdlEveningStar(this TechnicalAnalysis.Common.Prices prices, double penetration);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningStar(thisTechnicalAnalysis.Common.Prices,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlEveningStar(thisTechnicalAnalysis.Common.Prices,double).penetration'></a>

`penetration` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

How far the last bar must go into the body of the first one, as a fraction of it\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.