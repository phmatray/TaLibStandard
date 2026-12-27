#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.KstExt\(this Prices, int, int, int, int, int, int, int, int, int, MAType, MAType\) Method

Know Sure Thing with Controllable Averages, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.KstExt\.

```csharp
public static (double[] KST,double[] KSTSignal) KstExt(this TechnicalAnalysis.Common.Prices prices, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int ma1Period=10, int ma2Period=10, int ma3Period=10, int ma4Period=15, int signalPeriod=9, TechnicalAnalysis.Common.MAType rocMAType=TechnicalAnalysis.Common.MAType.Sma, TechnicalAnalysis.Common.MAType signalMAType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma1Period'></a>

`ma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 1 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma2Period'></a>

`ma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 2 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma3Period'></a>

`ma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 3 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma4Period'></a>

`ma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 4 \(default 15; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the signal\-line MA \(default 9; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).rocMAType'></a>

`rocMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type smoothing the four legs \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.KstExt(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalMAType'></a>

`signalMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type for the signal line \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.