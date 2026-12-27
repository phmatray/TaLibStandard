#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Kst Method

| Overloads | |
| :--- | :--- |
| [Kst\(double\[\], int, int, int, int, int, int, int, int, int\)](TAMath.Kst.md#TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kst\(double\[\], int, int, int, int, int, int, int, int, int\)') | Know Sure Thing: Martin J\. Pring's momentum oscillator, a weighted sum of four smoothed rates of change with a moving\-average signal line\. Each leg smooths a rate of change over a different span, and the longer legs carry the larger weights, so the line follows the dominant trend while the short legs make it turn early\. Readings above zero mean the combined momentum is positive\. The usual signals are the line crossing its signal line and the line changing direction\. The level is unbounded, and the usual comparison is against the line's own history\. |
| [Kst\(int, int, double\[\], int, int, int, int, int, int, int, int, int\)](TAMath.Kst.md#TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kst\(int, int, double\[\], int, int, int, int, int, int, int, int, int\)') | Know Sure Thing: Martin J\. Pring's momentum oscillator, a weighted sum of four smoothed rates of change with a moving\-average signal line\. Each leg smooths a rate of change over a different span, and the longer legs carry the larger weights, so the line follows the dominant trend while the short legs make it turn early\. Readings above zero mean the combined momentum is positive\. The usual signals are the line crossing its signal line and the line changing direction\. The level is unbounded, and the usual comparison is against the line's own history\. |
| [Kst\(int, int, float\[\], int, int, int, int, int, int, int, int, int\)](TAMath.Kst.md#TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kst\(int, int, float\[\], int, int, int, int, int, int, int, int, int\)') | Know Sure Thing: Martin J\. Pring's momentum oscillator, a weighted sum of four smoothed rates of change with a moving\-average signal line\. Each leg smooths a rate of change over a different span, and the longer legs carry the larger weights, so the line follows the dominant trend while the short legs make it turn early\. Readings above zero mean the combined momentum is positive\. The usual signals are the line crossing its signal line and the line changing direction\. The level is unbounded, and the usual comparison is against the line's own history\. |

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int)'></a>

## TAMath\.Kst\(double\[\], int, int, int, int, int, int, int, int, int\) Method

Know Sure Thing: Martin J\. Pring's momentum oscillator, a weighted sum of four smoothed rates of change with a moving\-average signal line\. Each leg smooths a rate of change over a different span, and the longer legs carry the larger weights, so the line follows the dominant trend while the short legs make it turn early\. Readings above zero mean the combined momentum is positive\. The usual signals are the line crossing its signal line and the line changing direction\. The level is unbounded, and the usual comparison is against the line's own history\.

```csharp
public static TechnicalAnalysis.Functions.KstResult Kst(double[] real, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int sma1Period=10, int sma2Period=10, int sma3Period=10, int sma4Period=15, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series \(canonically the close\)

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).sma1Period'></a>

`sma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 1 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).sma2Period'></a>

`sma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 2 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).sma3Period'></a>

`sma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 3 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).sma4Period'></a>

`sma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 4 \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(double[],int,int,int,int,int,int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period of the signal line \(default 9; range 1\.\.100000\)\.

#### Returns
[KstResult](KstResult.md 'TechnicalAnalysis\.Functions\.KstResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int)'></a>

## TAMath\.Kst\(int, int, double\[\], int, int, int, int, int, int, int, int, int\) Method

Know Sure Thing: Martin J\. Pring's momentum oscillator, a weighted sum of four smoothed rates of change with a moving\-average signal line\. Each leg smooths a rate of change over a different span, and the longer legs carry the larger weights, so the line follows the dominant trend while the short legs make it turn early\. Readings above zero mean the combined momentum is positive\. The usual signals are the line crossing its signal line and the line changing direction\. The level is unbounded, and the usual comparison is against the line's own history\.

```csharp
public static TechnicalAnalysis.Functions.KstResult Kst(int startIdx, int endIdx, double[] real, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int sma1Period=10, int sma2Period=10, int sma3Period=10, int sma4Period=15, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series \(canonically the close\)

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).sma1Period'></a>

`sma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 1 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).sma2Period'></a>

`sma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 2 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).sma3Period'></a>

`sma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 3 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).sma4Period'></a>

`sma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 4 \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period of the signal line \(default 9; range 1\.\.100000\)\.

#### Returns
[KstResult](KstResult.md 'TechnicalAnalysis\.Functions\.KstResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int)'></a>

## TAMath\.Kst\(int, int, float\[\], int, int, int, int, int, int, int, int, int\) Method

Know Sure Thing: Martin J\. Pring's momentum oscillator, a weighted sum of four smoothed rates of change with a moving\-average signal line\. Each leg smooths a rate of change over a different span, and the longer legs carry the larger weights, so the line follows the dominant trend while the short legs make it turn early\. Readings above zero mean the combined momentum is positive\. The usual signals are the line crossing its signal line and the line changing direction\. The level is unbounded, and the usual comparison is against the line's own history\.

```csharp
public static TechnicalAnalysis.Functions.KstResult Kst(int startIdx, int endIdx, float[] real, int roc1Period=10, int roc2Period=15, int roc3Period=20, int roc4Period=30, int sma1Period=10, int sma2Period=10, int sma3Period=10, int sma4Period=15, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series \(canonically the close\)

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 1 \(weight 1\) \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 2 \(weight 2\) \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).roc3Period'></a>

`roc3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 3 \(weight 3\) \(default 20; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).roc4Period'></a>

`roc4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rate\-of\-change period of leg 4 \(weight 4\) \(default 30; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).sma1Period'></a>

`sma1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 1 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).sma2Period'></a>

`sma2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 2 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).sma3Period'></a>

`sma3Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 3 \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).sma4Period'></a>

`sma4Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period smoothing leg 4 \(default 15; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kst(int,int,float[],int,int,int,int,int,int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Simple\-moving\-average period of the signal line \(default 9; range 1\.\.100000\)\.

#### Returns
[KstResult](KstResult.md 'TechnicalAnalysis\.Functions\.KstResult')  
The values, from the bar `BegIdx`\.