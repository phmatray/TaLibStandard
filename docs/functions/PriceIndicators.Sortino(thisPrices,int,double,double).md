#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Sortino\(this Prices, int, double, double\) Method

Sortino Ratio, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Sortino\.

```csharp
public static double[] Sortino(this TechnicalAnalysis.Common.Prices prices, int timePeriod=20, double mar=0.0, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Sortino(thisTechnicalAnalysis.Common.Prices,int,double,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Sortino(thisTechnicalAnalysis.Common.Prices,int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of returns in the window; one price more is read \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Sortino(thisTechnicalAnalysis.Common.Prices,int,double,double).mar'></a>

`mar` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Minimum acceptable return per bar; returns below it are the downside \(default 0\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Sortino(thisTechnicalAnalysis.Common.Prices,int,double,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Bars per year; the per\-bar ratio is multiplied by its square root \(default 252; minimum 0\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.