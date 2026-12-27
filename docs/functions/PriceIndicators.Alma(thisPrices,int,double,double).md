#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Alma\(this Prices, int, double, double\) Method

Arnaud Legoux Moving Average, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Alma\.

```csharp
public static double[] Alma(this TechnicalAnalysis.Common.Prices prices, int timePeriod=9, double sigma=6.0, double offset=0.85);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alma(thisTechnicalAnalysis.Common.Prices,int,double,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alma(thisTechnicalAnalysis.Common.Prices,int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 9; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alma(thisTechnicalAnalysis.Common.Prices,int,double,double).sigma'></a>

`sigma` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Divides the period to give the Gaussian's width in bars \(default 6; minimum 0\.01\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alma(thisTechnicalAnalysis.Common.Prices,int,double,double).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Position of the peak weight, 0 at the oldest bar and 1 at the newest \(default 0\.85; range 0\.\.1\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.