#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Dx Method

| Overloads | |
| :--- | :--- |
| [Dx\(this Prices\)](PriceIndicators.Dx.md#TechnicalAnalysis.Functions.PriceIndicators.Dx(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Functions\.PriceIndicators\.Dx\(this TechnicalAnalysis\.Common\.Prices\)') | Directional Movement Index, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dx\. |
| [Dx\(this Prices, int\)](PriceIndicators.Dx.md#TechnicalAnalysis.Functions.PriceIndicators.Dx(thisTechnicalAnalysis.Common.Prices,int) 'TechnicalAnalysis\.Functions\.PriceIndicators\.Dx\(this TechnicalAnalysis\.Common\.Prices, int\)') | Directional Movement Index, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dx\. |

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dx(thisTechnicalAnalysis.Common.Prices)'></a>

## PriceIndicators\.Dx\(this Prices\) Method

Directional Movement Index, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dx\.

```csharp
public static double[] Dx(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dx(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dx(thisTechnicalAnalysis.Common.Prices,int)'></a>

## PriceIndicators\.Dx\(this Prices, int\) Method

Directional Movement Index, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dx\.

```csharp
public static double[] Dx(this TechnicalAnalysis.Common.Prices prices, int timePeriod);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dx(thisTechnicalAnalysis.Common.Prices,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Dx(thisTechnicalAnalysis.Common.Prices,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of periods to use in the calculation \(default: 14\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.