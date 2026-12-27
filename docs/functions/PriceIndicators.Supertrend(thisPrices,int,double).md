#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Supertrend\(this Prices, int, double\) Method

Supertrend, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Supertrend\.

```csharp
public static (double[] SupertrendValue,int[] Trend) Supertrend(this TechnicalAnalysis.Common.Prices prices, int timePeriod=10, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Supertrend(thisTechnicalAnalysis.Common.Prices,int,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Supertrend(thisTechnicalAnalysis.Common.Prices,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Supertrend(thisTechnicalAnalysis.Common.Prices,int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to set the band width \(default 3; minimum 0\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.