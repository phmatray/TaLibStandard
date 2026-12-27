#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Rvir\(this Prices, int, int\) Method

Relative Volatility Index, Refined, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Rvir\.

```csharp
public static double[] Rvir(this TechnicalAnalysis.Common.Prices prices, int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Rvir(thisTechnicalAnalysis.Common.Prices,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Rvir(thisTechnicalAnalysis.Common.Prices,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Wilder smoothing period applied to both legs of both indices \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Rvir(thisTechnicalAnalysis.Common.Prices,int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values each standard deviation spans \(default 10; range 2\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.