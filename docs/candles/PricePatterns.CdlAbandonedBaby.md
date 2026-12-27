#### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md 'Atypical\.TechnicalAnalysis\.Candles')
### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md#TechnicalAnalysis.Candles 'TechnicalAnalysis\.Candles').[PricePatterns](PricePatterns.md 'TechnicalAnalysis\.Candles\.PricePatterns')

## PricePatterns\.CdlAbandonedBaby Method

| Overloads | |
| :--- | :--- |
| [CdlAbandonedBaby\(this Prices\)](PricePatterns.CdlAbandonedBaby.md#TechnicalAnalysis.Candles.PricePatterns.CdlAbandonedBaby(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlAbandonedBaby\(this TechnicalAnalysis\.Common\.Prices\)') | Abandoned Baby, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlAbandonedBaby\. |
| [CdlAbandonedBaby\(this Prices, double\)](PricePatterns.CdlAbandonedBaby.md#TechnicalAnalysis.Candles.PricePatterns.CdlAbandonedBaby(thisTechnicalAnalysis.Common.Prices,double) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlAbandonedBaby\(this TechnicalAnalysis\.Common\.Prices, double\)') | Abandoned Baby, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlAbandonedBaby\. |

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlAbandonedBaby(thisTechnicalAnalysis.Common.Prices)'></a>

## PricePatterns\.CdlAbandonedBaby\(this Prices\) Method

Abandoned Baby, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlAbandonedBaby\.

```csharp
public static int[] CdlAbandonedBaby(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlAbandonedBaby(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlAbandonedBaby(thisTechnicalAnalysis.Common.Prices,double)'></a>

## PricePatterns\.CdlAbandonedBaby\(this Prices, double\) Method

Abandoned Baby, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlAbandonedBaby\.

```csharp
public static int[] CdlAbandonedBaby(this TechnicalAnalysis.Common.Prices prices, double penetration);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlAbandonedBaby(thisTechnicalAnalysis.Common.Prices,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlAbandonedBaby(thisTechnicalAnalysis.Common.Prices,double).penetration'></a>

`penetration` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

How far the last bar must go into the body of the first one, as a fraction of it\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.