#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.MinusDI Method

| Overloads | |
| :--- | :--- |
| [MinusDI\(this Prices\)](PriceIndicators.MinusDI.md#TechnicalAnalysis.Functions.PriceIndicators.MinusDI(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Functions\.PriceIndicators\.MinusDI\(this TechnicalAnalysis\.Common\.Prices\)') | Minus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MinusDI\. |
| [MinusDI\(this Prices, int\)](PriceIndicators.MinusDI.md#TechnicalAnalysis.Functions.PriceIndicators.MinusDI(thisTechnicalAnalysis.Common.Prices,int) 'TechnicalAnalysis\.Functions\.PriceIndicators\.MinusDI\(this TechnicalAnalysis\.Common\.Prices, int\)') | Minus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MinusDI\. |

<a name='TechnicalAnalysis.Functions.PriceIndicators.MinusDI(thisTechnicalAnalysis.Common.Prices)'></a>

## PriceIndicators\.MinusDI\(this Prices\) Method

Minus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MinusDI\.

```csharp
public static double[] MinusDI(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.MinusDI(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.MinusDI(thisTechnicalAnalysis.Common.Prices,int)'></a>

## PriceIndicators\.MinusDI\(this Prices, int\) Method

Minus Directional Indicator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MinusDI\.

```csharp
public static double[] MinusDI(this TechnicalAnalysis.Common.Prices prices, int timePeriod);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.MinusDI(thisTechnicalAnalysis.Common.Prices,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.MinusDI(thisTechnicalAnalysis.Common.Prices,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of periods to use in the calculation \(default: 14\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.