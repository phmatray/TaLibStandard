#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Ac\(this Prices, int, int, int\) Method

Accelerator/Decelerator Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ac\.

```csharp
public static double[] Ac(this TechnicalAnalysis.Common.Prices prices, int fastPeriod=5, int slowPeriod=34, int signalPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ac(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ac(thisTechnicalAnalysis.Common.Prices,int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the short moving average of the median price \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ac(thisTechnicalAnalysis.Common.Prices,int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the long moving average of the median price \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ac(thisTechnicalAnalysis.Common.Prices,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the moving average taken over the oscillator \(default 5; range 2\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.