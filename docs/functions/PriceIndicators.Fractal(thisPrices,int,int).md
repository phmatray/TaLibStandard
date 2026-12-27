#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Fractal\(this Prices, int, int\) Method

Williams Fractal, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Fractal\.

```csharp
public static (int[] SwingHigh,int[] SwingLow) Fractal(this TechnicalAnalysis.Common.Prices prices, int leftBars=2, int rightBars=2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Fractal(thisTechnicalAnalysis.Common.Prices,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Fractal(thisTechnicalAnalysis.Common.Prices,int,int).leftBars'></a>

`leftBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars before the pivot that it must strictly dominate \(default 2; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Fractal(thisTechnicalAnalysis.Common.Prices,int,int).rightBars'></a>

`rightBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars after the pivot that it must strictly dominate, and the delay before the verdict is reported \(default 2; range 1\.\.100000\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.