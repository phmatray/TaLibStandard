#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Kvo\(this Prices, int, int, int\) Method

Klinger Volume Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kvo\.

```csharp
public static (double[] KVO,double[] KVOSignal) Kvo(this TechnicalAnalysis.Common.Prices prices, int fastPeriod=34, int slowPeriod=55, int signalPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kvo(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kvo(thisTechnicalAnalysis.Common.Prices,int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the faster smoothing of the volume force \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kvo(thisTechnicalAnalysis.Common.Prices,int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slower smoothing of the volume force \(default 55; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kvo(thisTechnicalAnalysis.Common.Prices,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the trigger line \(default 13; range 2\.\.100000\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.