#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.T3\(this Prices, int, double\) Method

T3 Moving Average, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.T3\.

```csharp
public static double[] T3(this TechnicalAnalysis.Common.Prices prices, int timePeriod=5, double vFactor=0.7);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.T3(thisTechnicalAnalysis.Common.Prices,int,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.T3(thisTechnicalAnalysis.Common.Prices,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of periods to use in the T3 calculation\. Default is 5\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.T3(thisTechnicalAnalysis.Common.Prices,int,double).vFactor'></a>

`vFactor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The volume factor \(0\-1\) that controls the smoothing\. Default is 0\.7\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.