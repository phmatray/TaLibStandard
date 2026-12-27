#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Crsi\(this Prices, int, int, int\) Method

Connors RSI, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Crsi\.

```csharp
public static double[] Crsi(this TechnicalAnalysis.Common.Prices prices, int timePeriod=3, int streakPeriod=2, int rankPeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Crsi(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Crsi(thisTechnicalAnalysis.Common.Prices,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the closes \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Crsi(thisTechnicalAnalysis.Common.Prices,int,int,int).streakPeriod'></a>

`streakPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the up/down streak \(default 2; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Crsi(thisTechnicalAnalysis.Common.Prices,int,int,int).rankPeriod'></a>

`rankPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of earlier one\-bar returns each return is ranked against \(default 100; range 2\.\.10000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.