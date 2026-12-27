#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Vidya\(this Prices, int, int\) Method

Variable Index Dynamic Average, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Vidya\.

```csharp
public static double[] Vidya(this TechnicalAnalysis.Common.Prices prices, int timePeriod=12, int cmoPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Vidya(thisTechnicalAnalysis.Common.Prices,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Vidya(thisTechnicalAnalysis.Common.Prices,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The EMA length whose alpha the CMO scales \(default 12; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Vidya(thisTechnicalAnalysis.Common.Prices,int,int).cmoPeriod'></a>

`cmoPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing price changes in the CMO \(default 9; range 2\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.