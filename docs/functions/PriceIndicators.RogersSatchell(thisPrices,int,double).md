#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.RogersSatchell\(this Prices, int, double\) Method

Rogers\-Satchell Volatility, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.RogersSatchell\.

```csharp
public static double[] RogersSatchell(this TechnicalAnalysis.Common.Prices prices, int timePeriod=10, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.RogersSatchell(thisTechnicalAnalysis.Common.Prices,int,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.RogersSatchell(thisTechnicalAnalysis.Common.Prices,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window\. `n = 1` is the paper's own single\-bar estimator \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.RogersSatchell(thisTechnicalAnalysis.Common.Prices,int,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Periods per year\. Pass 1 for the per\-bar figure \(default 252; minimum 0\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.