#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.AdOsc\(this Prices, int, int\) Method

Chaikin A/D Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.AdOsc\.

```csharp
public static double[] AdOsc(this TechnicalAnalysis.Common.Prices prices, int fastPeriod=3, int slowPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.AdOsc(thisTechnicalAnalysis.Common.Prices,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.AdOsc(thisTechnicalAnalysis.Common.Prices,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The period for the fast exponential moving average \(default: 3\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.AdOsc(thisTechnicalAnalysis.Common.Prices,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The period for the slow exponential moving average \(default: 10\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.