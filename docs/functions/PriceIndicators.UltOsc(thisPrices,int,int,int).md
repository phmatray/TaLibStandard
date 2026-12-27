#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.UltOsc\(this Prices, int, int, int\) Method

Ultimate Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.UltOsc\.

```csharp
public static double[] UltOsc(this TechnicalAnalysis.Common.Prices prices, int timePeriod1=7, int timePeriod2=14, int timePeriod3=28);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.UltOsc(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.UltOsc(thisTechnicalAnalysis.Common.Prices,int,int,int).timePeriod1'></a>

`timePeriod1` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first time period \(short\-term, default: 7\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.UltOsc(thisTechnicalAnalysis.Common.Prices,int,int,int).timePeriod2'></a>

`timePeriod2` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The second time period \(intermediate\-term, default: 14\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.UltOsc(thisTechnicalAnalysis.Common.Prices,int,int,int).timePeriod3'></a>

`timePeriod3` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The third time period \(long\-term, default: 28\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.