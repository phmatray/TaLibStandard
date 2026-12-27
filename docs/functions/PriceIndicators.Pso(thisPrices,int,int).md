#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Pso\(this Prices, int, int\) Method

Premier Stochastic Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Pso\.

```csharp
public static double[] Pso(this TechnicalAnalysis.Common.Prices prices, int fastKPeriod=8, int emaPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Pso(thisTechnicalAnalysis.Common.Prices,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Pso(thisTechnicalAnalysis.Common.Prices,int,int).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Time period for building the Fast\-K line \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Pso(thisTechnicalAnalysis.Common.Prices,int,int).emaPeriod'></a>

`emaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of each of the two smoothing passes \(default 5; range 1\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.