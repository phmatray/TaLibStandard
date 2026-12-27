#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Kc\(this Prices, int, int, double\) Method

Keltner Channels, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kc\.

```csharp
public static (double[] RealUpperBand,double[] RealMiddleBand,double[] RealLowerBand) Kc(this TechnicalAnalysis.Common.Prices prices, int timePeriod=20, int atrPeriod=10, double nbDev=2.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kc(thisTechnicalAnalysis.Common.Prices,int,int,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kc(thisTechnicalAnalysis.Common.Prices,int,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the typical price moving average \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kc(thisTechnicalAnalysis.Common.Prices,int,int,double).atrPeriod'></a>

`atrPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kc(thisTechnicalAnalysis.Common.Prices,int,int,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range \(default 2\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.