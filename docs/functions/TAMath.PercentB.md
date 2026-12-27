#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.PercentB Method

| Overloads | |
| :--- | :--- |
| [PercentB\(double\[\], int, double, double, MAType\)](TAMath.PercentB.md#TechnicalAnalysis.Functions.TAMath.PercentB(double[],int,double,double,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.PercentB\(double\[\], int, double, double, TechnicalAnalysis\.Common\.MAType\)') | Bollinger Bands %B: where the input sits relative to its Bollinger Bands, 0 at the lower band and 1 at the upper band\. Values below 0 or above 1 mean the input is outside the bands\. |
| [PercentB\(int, int, double\[\], int, double, double, MAType\)](TAMath.PercentB.md#TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.PercentB\(int, int, double\[\], int, double, double, TechnicalAnalysis\.Common\.MAType\)') | Bollinger Bands %B: where the input sits relative to its Bollinger Bands, 0 at the lower band and 1 at the upper band\. Values below 0 or above 1 mean the input is outside the bands\. |
| [PercentB\(int, int, float\[\], int, double, double, MAType\)](TAMath.PercentB.md#TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.PercentB\(int, int, float\[\], int, double, double, TechnicalAnalysis\.Common\.MAType\)') | Bollinger Bands %B: where the input sits relative to its Bollinger Bands, 0 at the lower band and 1 at the upper band\. Values below 0 or above 1 mean the input is outside the bands\. |

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(double[],int,double,double,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.PercentB\(double\[\], int, double, double, MAType\) Method

Bollinger Bands %B: where the input sits relative to its Bollinger Bands, 0 at the lower band and 1 at the upper band\. Values below 0 or above 1 mean the input is outside the bands\.

```csharp
public static TechnicalAnalysis.Functions.PercentBResult PercentB(double[] real, int timePeriod=20, double nbDevUp=2.0, double nbDevDn=2.0, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(double[],int,double,double,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input data series\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(double[],int,double,double,TechnicalAnalysis.Common.MAType).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Periods for the MA and standard deviation \(default 20; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(double[],int,double,double,TechnicalAnalysis.Common.MAType).nbDevUp'></a>

`nbDevUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Standard\-deviation multiplier for the upper band \(default 2\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(double[],int,double,double,TechnicalAnalysis.Common.MAType).nbDevDn'></a>

`nbDevDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Standard\-deviation multiplier for the lower band \(default 2\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(double[],int,double,double,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving\-average type for the middle band \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[PercentBResult](PercentBResult.md 'TechnicalAnalysis\.Functions\.PercentBResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.PercentB\(int, int, double\[\], int, double, double, MAType\) Method

Bollinger Bands %B: where the input sits relative to its Bollinger Bands, 0 at the lower band and 1 at the upper band\. Values below 0 or above 1 mean the input is outside the bands\.

```csharp
public static TechnicalAnalysis.Functions.PercentBResult PercentB(int startIdx, int endIdx, double[] real, int timePeriod=20, double nbDevUp=2.0, double nbDevDn=2.0, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input data series\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Periods for the MA and standard deviation \(default 20; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).nbDevUp'></a>

`nbDevUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Standard\-deviation multiplier for the upper band \(default 2\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).nbDevDn'></a>

`nbDevDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Standard\-deviation multiplier for the lower band \(default 2\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving\-average type for the middle band \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[PercentBResult](PercentBResult.md 'TechnicalAnalysis\.Functions\.PercentBResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.PercentB\(int, int, float\[\], int, double, double, MAType\) Method

Bollinger Bands %B: where the input sits relative to its Bollinger Bands, 0 at the lower band and 1 at the upper band\. Values below 0 or above 1 mean the input is outside the bands\.

```csharp
public static TechnicalAnalysis.Functions.PercentBResult PercentB(int startIdx, int endIdx, float[] real, int timePeriod=20, double nbDevUp=2.0, double nbDevDn=2.0, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input data series\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Periods for the MA and standard deviation \(default 20; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).nbDevUp'></a>

`nbDevUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Standard\-deviation multiplier for the upper band \(default 2\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).nbDevDn'></a>

`nbDevDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Standard\-deviation multiplier for the lower band \(default 2\)\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentB(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving\-average type for the middle band \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[PercentBResult](PercentBResult.md 'TechnicalAnalysis\.Functions\.PercentBResult')  
The values, from the bar `BegIdx`\.