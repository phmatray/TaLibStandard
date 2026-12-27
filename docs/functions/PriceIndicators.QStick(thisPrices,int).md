#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.QStick\(this Prices, int\) Method

Qstick, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.QStick\.

```csharp
public static double[] QStick(this TechnicalAnalysis.Common.Prices prices, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.QStick(thisTechnicalAnalysis.Common.Prices,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.QStick(thisTechnicalAnalysis.Common.Prices,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars averaged\. Default 10, matching Tulip Indicators and pandas\-ta\-classic\. Other packages differ: TraderEvolution documents 1, and AmiBroker community code commonly uses 8 \(default 10; range 1\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.