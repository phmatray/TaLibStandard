#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Percentile\(this Prices, int, double\) Method

Percentile, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Percentile\.

```csharp
public static double[] Percentile(this TechnicalAnalysis.Common.Prices prices, int timePeriod=100, double percentile=50.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Percentile(thisTechnicalAnalysis.Common.Prices,int,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Percentile(thisTechnicalAnalysis.Common.Prices,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the trailing window \(default 100; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Percentile(thisTechnicalAnalysis.Common.Prices,int,double).percentile'></a>

`percentile` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percentage position within the sorted window \(default 50; range 0\.\.100\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.