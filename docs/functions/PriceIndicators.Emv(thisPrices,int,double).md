#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Emv\(this Prices, int, double\) Method

Ease of Movement, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Emv\.

```csharp
public static double[] Emv(this TechnicalAnalysis.Common.Prices prices, int timePeriod=14, double volumeDivisor=10000.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Emv(thisTechnicalAnalysis.Common.Prices,int,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Emv(thisTechnicalAnalysis.Common.Prices,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of one\-bar values in the simple moving average \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Emv(thisTechnicalAnalysis.Common.Prices,int,double).volumeDivisor'></a>

`volumeDivisor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Volume is divided by this before it forms the box ratio \(default 10000; minimum 1\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.