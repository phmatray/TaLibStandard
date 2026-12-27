#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Mama Method

| Overloads | |
| :--- | :--- |
| [Mama\(this Prices\)](PriceIndicators.Mama.md#TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices) 'TechnicalAnalysis\.Functions\.PriceIndicators\.Mama\(this TechnicalAnalysis\.Common\.Prices\)') | MESA Adaptive Moving Average, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mama\. |
| [Mama\(this Prices, double, double\)](PriceIndicators.Mama.md#TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices,double,double) 'TechnicalAnalysis\.Functions\.PriceIndicators\.Mama\(this TechnicalAnalysis\.Common\.Prices, double, double\)') | MESA Adaptive Moving Average, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mama\. |

<a name='TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices)'></a>

## PriceIndicators\.Mama\(this Prices\) Method

MESA Adaptive Moving Average, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mama\.

```csharp
public static (double[] MAMA,double[] FAMA) Mama(this TechnicalAnalysis.Common.Prices prices);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices,double,double)'></a>

## PriceIndicators\.Mama\(this Prices, double, double\) Method

MESA Adaptive Moving Average, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mama\.

```csharp
public static (double[] MAMA,double[] FAMA) Mama(this TechnicalAnalysis.Common.Prices prices, double fastLimit, double slowLimit);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices,double,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices,double,double).fastLimit'></a>

`fastLimit` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The fast limit parameter for adaptation speed \(default: 0\.5\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Mama(thisTechnicalAnalysis.Common.Prices,double,double).slowLimit'></a>

`slowLimit` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The slow limit parameter for adaptation speed \(default: 0\.05\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.