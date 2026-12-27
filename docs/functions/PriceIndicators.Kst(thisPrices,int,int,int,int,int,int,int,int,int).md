#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Kst\(this Prices, int, int, int, int, int, int, int, int, int\) Method

Know Sure Thing, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kst\.

```csharp
public static (double[] KST,double[] KSTSignal) Kst(this TechnicalAnalysis.Common.Prices prices, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int sma1Period=10, int sma2Period=10, int sma3Period=10, int sma4Period=15, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).sma1Period'></a>

`sma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 1 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).sma2Period'></a>

`sma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 2 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).sma3Period'></a>

`sma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 3 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).sma4Period'></a>

`sma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 4 \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Kst(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period of the signal line \(default 9; range 1\.\.100000\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.