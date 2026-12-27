#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.KstExt Method

| Overloads | |
| :--- | :--- |
| [KstExt\(double\[\], int, int, int, int, int, int, int, int, int, MAType, MAType\)](TAMath.KstExt.md#TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.KstExt\(double\[\], int, int, int, int, int, int, int, int, int, TechnicalAnalysis\.Common\.MAType, TechnicalAnalysis\.Common\.MAType\)') | Know Sure Thing with selectable moving averages: Pring's weighted sum of four smoothed rates of change, with a signal line\. One MA type smooths the four legs and another the signal line\. `KST` is Pring's definition, with simple averages throughout\. Formulas published since then smooth the legs exponentially, and Pring allows a simple or an exponential signal line\. The reading is the same as `KST`'s: above zero the combined momentum is positive, and the usual signals are the line crossing its signal line and the line changing direction\. |
| [KstExt\(int, int, double\[\], int, int, int, int, int, int, int, int, int, MAType, MAType\)](TAMath.KstExt.md#TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.KstExt\(int, int, double\[\], int, int, int, int, int, int, int, int, int, TechnicalAnalysis\.Common\.MAType, TechnicalAnalysis\.Common\.MAType\)') | Know Sure Thing with selectable moving averages: Pring's weighted sum of four smoothed rates of change, with a signal line\. One MA type smooths the four legs and another the signal line\. `KST` is Pring's definition, with simple averages throughout\. Formulas published since then smooth the legs exponentially, and Pring allows a simple or an exponential signal line\. The reading is the same as `KST`'s: above zero the combined momentum is positive, and the usual signals are the line crossing its signal line and the line changing direction\. |
| [KstExt\(int, int, float\[\], int, int, int, int, int, int, int, int, int, MAType, MAType\)](TAMath.KstExt.md#TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.KstExt\(int, int, float\[\], int, int, int, int, int, int, int, int, int, TechnicalAnalysis\.Common\.MAType, TechnicalAnalysis\.Common\.MAType\)') | Know Sure Thing with selectable moving averages: Pring's weighted sum of four smoothed rates of change, with a signal line\. One MA type smooths the four legs and another the signal line\. `KST` is Pring's definition, with simple averages throughout\. Formulas published since then smooth the legs exponentially, and Pring allows a simple or an exponential signal line\. The reading is the same as `KST`'s: above zero the combined momentum is positive, and the usual signals are the line crossing its signal line and the line changing direction\. |

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.KstExt\(double\[\], int, int, int, int, int, int, int, int, int, MAType, MAType\) Method

Know Sure Thing with selectable moving averages: Pring's weighted sum of four smoothed rates of change, with a signal line\. One MA type smooths the four legs and another the signal line\. `KST` is Pring's definition, with simple averages throughout\. Formulas published since then smooth the legs exponentially, and Pring allows a simple or an exponential signal line\. The reading is the same as `KST`'s: above zero the combined momentum is positive, and the usual signals are the line crossing its signal line and the line changing direction\.

```csharp
public static TechnicalAnalysis.Functions.KstExtResult KstExt(double[] real, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int ma1Period=10, int ma2Period=10, int ma3Period=10, int ma4Period=15, int signalPeriod=9, TechnicalAnalysis.Common.MAType rocMAType=TechnicalAnalysis.Common.MAType.Sma, TechnicalAnalysis.Common.MAType signalMAType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series \(canonically the close\)

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma1Period'></a>

`ma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 1 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma2Period'></a>

`ma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 2 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma3Period'></a>

`ma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 3 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma4Period'></a>

`ma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 4 \(default 15; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the signal\-line MA \(default 9; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).rocMAType'></a>

`rocMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type smoothing the four legs \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalMAType'></a>

`signalMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type for the signal line \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[KstExtResult](KstExtResult.md 'TechnicalAnalysis\.Functions\.KstExtResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.KstExt\(int, int, double\[\], int, int, int, int, int, int, int, int, int, MAType, MAType\) Method

Know Sure Thing with selectable moving averages: Pring's weighted sum of four smoothed rates of change, with a signal line\. One MA type smooths the four legs and another the signal line\. `KST` is Pring's definition, with simple averages throughout\. Formulas published since then smooth the legs exponentially, and Pring allows a simple or an exponential signal line\. The reading is the same as `KST`'s: above zero the combined momentum is positive, and the usual signals are the line crossing its signal line and the line changing direction\.

```csharp
public static TechnicalAnalysis.Functions.KstExtResult KstExt(int startIdx, int endIdx, double[] real, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int ma1Period=10, int ma2Period=10, int ma3Period=10, int ma4Period=15, int signalPeriod=9, TechnicalAnalysis.Common.MAType rocMAType=TechnicalAnalysis.Common.MAType.Sma, TechnicalAnalysis.Common.MAType signalMAType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series \(canonically the close\)

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma1Period'></a>

`ma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 1 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma2Period'></a>

`ma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 2 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma3Period'></a>

`ma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 3 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma4Period'></a>

`ma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 4 \(default 15; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the signal\-line MA \(default 9; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).rocMAType'></a>

`rocMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type smoothing the four legs \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalMAType'></a>

`signalMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type for the signal line \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[KstExtResult](KstExtResult.md 'TechnicalAnalysis\.Functions\.KstExtResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.KstExt\(int, int, float\[\], int, int, int, int, int, int, int, int, int, MAType, MAType\) Method

Know Sure Thing with selectable moving averages: Pring's weighted sum of four smoothed rates of change, with a signal line\. One MA type smooths the four legs and another the signal line\. `KST` is Pring's definition, with simple averages throughout\. Formulas published since then smooth the legs exponentially, and Pring allows a simple or an exponential signal line\. The reading is the same as `KST`'s: above zero the combined momentum is positive, and the usual signals are the line crossing its signal line and the line changing direction\.

```csharp
public static TechnicalAnalysis.Functions.KstExtResult KstExt(int startIdx, int endIdx, float[] real, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int ma1Period=10, int ma2Period=10, int ma3Period=10, int ma4Period=15, int signalPeriod=9, TechnicalAnalysis.Common.MAType rocMAType=TechnicalAnalysis.Common.MAType.Sma, TechnicalAnalysis.Common.MAType signalMAType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series \(canonically the close\)

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma1Period'></a>

`ma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 1 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma2Period'></a>

`ma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 2 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma3Period'></a>

`ma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 3 \(default 10; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).ma4Period'></a>

`ma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the MA smoothing leg 4 \(default 15; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the signal\-line MA \(default 9; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).rocMAType'></a>

`rocMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type smoothing the four legs \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

<a name='TechnicalAnalysis.Functions.TAMath.KstExt(int,int,float[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType).signalMAType'></a>

`signalMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type for the signal line \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[KstExtResult](KstExtResult.md 'TechnicalAnalysis\.Functions\.KstExtResult')  
The values, from the bar `BegIdx`\.