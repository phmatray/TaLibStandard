#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Dosc\(this Prices, int, int, int, int\) Method

Derivative Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dosc\.

```csharp
public static double[] Dosc(this TechnicalAnalysis.Common.Prices prices, int timePeriod=14, int firstPeriod=5, int secondPeriod=3, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dosc(thisTechnicalAnalysis.Common.Prices,int,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dosc(thisTechnicalAnalysis.Common.Prices,int,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI \(default 14; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dosc(thisTechnicalAnalysis.Common.Prices,int,int,int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the RSI \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dosc(thisTechnicalAnalysis.Common.Prices,int,int,int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dosc(thisTechnicalAnalysis.Common.Prices,int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average subtracted from the smoothed line \(default 9; range 2\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.