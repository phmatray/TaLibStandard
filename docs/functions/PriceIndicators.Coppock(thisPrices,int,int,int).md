#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Coppock\(this Prices, int, int, int\) Method

Coppock Curve, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Coppock\.

```csharp
public static double[] Coppock(this TechnicalAnalysis.Common.Prices prices, int wmaPeriod=10, int roc1Period=11, int roc2Period=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Coppock(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Coppock(thisTechnicalAnalysis.Common.Prices,int,int,int).wmaPeriod'></a>

`wmaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period for the ROC sum \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Coppock(thisTechnicalAnalysis.Common.Prices,int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Short rate\-of\-change period \(default 11; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Coppock(thisTechnicalAnalysis.Common.Prices,int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Long rate\-of\-change period \(default 14; range 1\.\.100000\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.