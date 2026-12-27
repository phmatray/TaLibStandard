#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.WaveTrend\(this Prices, int, int, int\) Method

WaveTrend Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.WaveTrend\.

```csharp
public static (double[] WT1,double[] WT2) WaveTrend(this TechnicalAnalysis.Common.Prices prices, int channelPeriod=10, int averagePeriod=21, int signalPeriod=4);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.WaveTrend(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.WaveTrend(thisTechnicalAnalysis.Common.Prices,int,int,int).channelPeriod'></a>

`channelPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the price channel, used by both the average and the deviation \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.WaveTrend(thisTechnicalAnalysis.Common.Prices,int,int,int).averagePeriod'></a>

`averagePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing for the oscillator line \(default 21; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.WaveTrend(thisTechnicalAnalysis.Common.Prices,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average making the signal line \(default 4; range 1\.\.100000\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.