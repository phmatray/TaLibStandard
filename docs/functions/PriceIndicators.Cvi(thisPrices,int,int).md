#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Cvi\(this Prices, int, int\) Method

Chaikin's Volatility, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Cvi\.

```csharp
public static double[] Cvi(this TechnicalAnalysis.Common.Prices prices, int timePeriod=10, int rocPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Cvi(thisTechnicalAnalysis.Common.Prices,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Cvi(thisTechnicalAnalysis.Common.Prices,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the exponential average of the high\-low spread \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Cvi(thisTechnicalAnalysis.Common.Prices,int,int).rocPeriod'></a>

`rocPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many bars back the percent change reaches \(default 10; range 1\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.