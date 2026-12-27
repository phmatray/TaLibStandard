#### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md 'Atypical\.TechnicalAnalysis\.Candles')
### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md#TechnicalAnalysis.Candles 'TechnicalAnalysis\.Candles').[PricePatterns](PricePatterns.md 'TechnicalAnalysis\.Candles\.PricePatterns')

## PricePatterns\.CdlDarkCloudCover Method

| Overloads | |
| :--- | :--- |
| [CdlDarkCloudCover\(this Prices\)](PricePatterns.CdlDarkCloudCover.md#TechnicalAnalysis.Candles.PricePatterns.CdlDarkCloudCover(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlDarkCloudCover\(this TechnicalAnalysis\.Common\.Prices\)') | Dark Cloud Cover, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlDarkCloudCover\. |
| [CdlDarkCloudCover\(this Prices, double\)](PricePatterns.CdlDarkCloudCover.md#TechnicalAnalysis.Candles.PricePatterns.CdlDarkCloudCover(thisTechnicalAnalysis.Common.Prices,double) 'TechnicalAnalysis\.Candles\.PricePatterns\.CdlDarkCloudCover\(this TechnicalAnalysis\.Common\.Prices, double\)') | Dark Cloud Cover, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlDarkCloudCover\. |

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlDarkCloudCover(thisTechnicalAnalysis.Common.Prices)'></a>

## PricePatterns\.CdlDarkCloudCover\(this Prices\) Method

Dark Cloud Cover, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlDarkCloudCover\.

```csharp
public static int[] CdlDarkCloudCover(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlDarkCloudCover(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlDarkCloudCover(thisTechnicalAnalysis.Common.Prices,double)'></a>

## PricePatterns\.CdlDarkCloudCover\(this Prices, double\) Method

Dark Cloud Cover, for each bar\. See [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle')\.CdlDarkCloudCover\.

```csharp
public static int[] CdlDarkCloudCover(this TechnicalAnalysis.Common.Prices prices, double penetration);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlDarkCloudCover(thisTechnicalAnalysis.Common.Prices,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Candles.PricePatterns.CdlDarkCloudCover(thisTechnicalAnalysis.Common.Prices,double).penetration'></a>

`penetration` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

How far the last bar must go into the body of the first one, as a fraction of it\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.