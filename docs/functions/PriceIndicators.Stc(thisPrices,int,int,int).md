#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Stc\(this Prices, int, int, int\) Method

Schaff Trend Cycle, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Stc\.

```csharp
public static double[] Stc(this TechnicalAnalysis.Common.Prices prices, int fastPeriod=23, int slowPeriod=50, int cyclePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stc(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stc(thisTechnicalAnalysis.Common.Prices,int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast EMA \(default 23; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stc(thisTechnicalAnalysis.Common.Prices,int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow EMA \(default 50; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Stc(thisTechnicalAnalysis.Common.Prices,int,int,int).cyclePeriod'></a>

`cyclePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of both stochastic stages \(default 10; range 2\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.