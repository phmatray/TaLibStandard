#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Sar\(this Prices, double, double\) Method

Parabolic SAR, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Sar\.

```csharp
public static double[] Sar(this TechnicalAnalysis.Common.Prices prices, double acceleration=0.02, double maximum=0.2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Sar(thisTechnicalAnalysis.Common.Prices,double,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Sar(thisTechnicalAnalysis.Common.Prices,double,double).acceleration'></a>

`acceleration` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The acceleration factor \(default: 0\.02\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Sar(thisTechnicalAnalysis.Common.Prices,double,double).maximum'></a>

`maximum` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The maximum acceleration factor \(default: 0\.2\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.