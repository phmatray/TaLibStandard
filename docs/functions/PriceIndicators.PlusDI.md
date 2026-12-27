#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.PlusDI Method

| Overloads | |
| :--- | :--- |
| [PlusDI\(this Prices\)](PriceIndicators.PlusDI.md#TechnicalAnalysis.Functions.PriceIndicators.PlusDI(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Functions\.PriceIndicators\.PlusDI\(this TechnicalAnalysis\.Common\.Prices\)') | Plus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.PlusDI\. |
| [PlusDI\(this Prices, int\)](PriceIndicators.PlusDI.md#TechnicalAnalysis.Functions.PriceIndicators.PlusDI(thisTechnicalAnalysis.Common.Prices,int) 'TechnicalAnalysis\.Functions\.PriceIndicators\.PlusDI\(this TechnicalAnalysis\.Common\.Prices, int\)') | Plus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.PlusDI\. |

<a name='TechnicalAnalysis.Functions.PriceIndicators.PlusDI(thisTechnicalAnalysis.Common.Prices)'></a>

## PriceIndicators\.PlusDI\(this Prices\) Method

Plus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.PlusDI\.

```csharp
public static double[] PlusDI(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.PlusDI(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.PlusDI(thisTechnicalAnalysis.Common.Prices,int)'></a>

## PriceIndicators\.PlusDI\(this Prices, int\) Method

Plus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.PlusDI\.

```csharp
public static double[] PlusDI(this TechnicalAnalysis.Common.Prices prices, int timePeriod);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.PlusDI(thisTechnicalAnalysis.Common.Prices,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.PlusDI(thisTechnicalAnalysis.Common.Prices,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of periods to use in the calculation \(default: 14\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.