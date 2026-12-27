#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Tsi\(this Prices, int, int\) Method

True Strength Index, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Tsi\.

```csharp
public static double[] Tsi(this TechnicalAnalysis.Common.Prices prices, int firstPeriod=25, int secondPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Tsi(thisTechnicalAnalysis.Common.Prices,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Tsi(thisTechnicalAnalysis.Common.Prices,int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the raw momentum \(default 25; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Tsi(thisTechnicalAnalysis.Common.Prices,int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 13; range 2\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.