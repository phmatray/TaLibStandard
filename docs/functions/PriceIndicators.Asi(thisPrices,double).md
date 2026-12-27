#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Asi\(this Prices, double\) Method

Accumulative Swing Index, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Asi\.

```csharp
public static double[] Asi(this TechnicalAnalysis.Common.Prices prices, double limitMove=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Asi(thisTechnicalAnalysis.Common.Prices,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Asi(thisTechnicalAnalysis.Common.Prices,double).limitMove'></a>

`limitMove` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Limit move, the largest one\-bar price move the index is scaled against, in price units \(default 3; minimum 0\.00000001\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.