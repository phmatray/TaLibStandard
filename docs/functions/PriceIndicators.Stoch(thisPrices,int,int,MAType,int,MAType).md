#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Stoch\(this Prices, int, int, MAType, int, MAType\) Method

Stochastic Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Stoch\.

```csharp
public static (double[] SlowK,double[] SlowD) Stoch(this TechnicalAnalysis.Common.Prices prices, int fastKPeriod=5, int slowKPeriod=3, TechnicalAnalysis.Common.MAType slowKMAType=TechnicalAnalysis.Common.MAType.Sma, int slowDPeriod=3, TechnicalAnalysis.Common.MAType slowDMAType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stoch(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stoch(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of periods for %K calculation \(default: 5\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stoch(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKPeriod'></a>

`slowKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The smoothing period for %K to get Slow %K \(default: 3\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stoch(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKMAType'></a>

`slowKMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

The type of moving average for Slow %K smoothing \(default: Simple MA\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stoch(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDPeriod'></a>

`slowDPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The smoothing period for Slow %K to get Slow %D \(default: 3\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stoch(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDMAType'></a>

`slowDMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

The type of moving average for Slow %D smoothing \(default: Simple MA\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.