#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Cksp\(this Prices, int, double, int\) Method

Chande Kroll Stop, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Cksp\.

```csharp
public static (double[] HighStop,double[] LowStop) Cksp(this TechnicalAnalysis.Common.Prices prices, int timePeriod=10, double multiplier=1.0, int stopPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Cksp(thisTechnicalAnalysis.Common.Prices,int,double,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Cksp(thisTechnicalAnalysis.Common.Prices,int,double,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of the highest high and lowest low, and smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Cksp(thisTechnicalAnalysis.Common.Prices,int,double,int).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to offset the first stops \(default 1; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Cksp(thisTechnicalAnalysis.Common.Prices,int,double,int).stopPeriod'></a>

`stopPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window over which each first stop takes its extreme \(default 9; range 1\.\.100000\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.