#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.SarExt\(this Prices, double, double, double, double, double, double, double, double\) Method

Parabolic SAR Extended, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SarExt\.

```csharp
public static double[] SarExt(this TechnicalAnalysis.Common.Prices prices, double startValue=0.0, double offsetOnReverse=0.0, double accelerationInitLong=0.02, double accelerationLong=0.02, double accelerationMaxLong=0.2, double accelerationInitShort=0.02, double accelerationShort=0.02, double accelerationMaxShort=0.2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).startValue'></a>

`startValue` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The starting value for the SAR \(default: 0\.0\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).offsetOnReverse'></a>

`offsetOnReverse` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The offset on reverse \(default: 0\.0\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).accelerationInitLong'></a>

`accelerationInitLong` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The initial acceleration for long positions \(default: 0\.02\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).accelerationLong'></a>

`accelerationLong` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The acceleration increment for long positions \(default: 0\.02\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).accelerationMaxLong'></a>

`accelerationMaxLong` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The maximum acceleration for long positions \(default: 0\.2\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).accelerationInitShort'></a>

`accelerationInitShort` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The initial acceleration for short positions \(default: 0\.02\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).accelerationShort'></a>

`accelerationShort` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The acceleration increment for short positions \(default: 0\.02\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SarExt(thisTechnicalAnalysis.Common.Prices,double,double,double,double,double,double,double,double).accelerationMaxShort'></a>

`accelerationMaxShort` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The maximum acceleration for short positions \(default: 0\.2\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.