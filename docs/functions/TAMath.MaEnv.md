#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.MaEnv Method

| Overloads | |
| :--- | :--- |
| [MaEnv\(double\[\], int, double, double, MAType\)](TAMath.MaEnv.md#TechnicalAnalysis.Functions.TAMath.MaEnv(double[],int,double,double,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.MaEnv\(double\[\], int, double, double, TechnicalAnalysis\.Common\.MAType\)') | Moving Average Envelope: a moving average with one band a fixed percentage above it and one a fixed percentage below\. The bands keep a constant proportional distance from the average, so price reaching a band reads as stretched relative to its recent mean, and a move beyond one as unusual strength or weakness\. |
| [MaEnv\(int, int, double\[\], int, double, double, MAType\)](TAMath.MaEnv.md#TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.MaEnv\(int, int, double\[\], int, double, double, TechnicalAnalysis\.Common\.MAType\)') | Moving Average Envelope: a moving average with one band a fixed percentage above it and one a fixed percentage below\. The bands keep a constant proportional distance from the average, so price reaching a band reads as stretched relative to its recent mean, and a move beyond one as unusual strength or weakness\. |
| [MaEnv\(int, int, float\[\], int, double, double, MAType\)](TAMath.MaEnv.md#TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.MaEnv\(int, int, float\[\], int, double, double, TechnicalAnalysis\.Common\.MAType\)') | Moving Average Envelope: a moving average with one band a fixed percentage above it and one a fixed percentage below\. The bands keep a constant proportional distance from the average, so price reaching a band reads as stretched relative to its recent mean, and a move beyond one as unusual strength or weakness\. |

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(double[],int,double,double,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.MaEnv\(double\[\], int, double, double, MAType\) Method

Moving Average Envelope: a moving average with one band a fixed percentage above it and one a fixed percentage below\. The bands keep a constant proportional distance from the average, so price reaching a band reads as stretched relative to its recent mean, and a move beyond one as unusual strength or weakness\.

```csharp
public static TechnicalAnalysis.Functions.MaEnvResult MaEnv(double[] real, int timePeriod=20, double percentUp=10.0, double percentDn=10.0, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(double[],int,double,double,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input data series\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(double[],int,double,double,TechnicalAnalysis.Common.MAType).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Periods of the moving average \(default 20; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(double[],int,double,double,TechnicalAnalysis.Common.MAType).percentUp'></a>

`percentUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average added to form the upper band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(double[],int,double,double,TechnicalAnalysis.Common.MAType).percentDn'></a>

`percentDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average subtracted to form the lower band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(double[],int,double,double,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving\-average type for the middle band \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[MaEnvResult](MaEnvResult.md 'TechnicalAnalysis\.Functions\.MaEnvResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.MaEnv\(int, int, double\[\], int, double, double, MAType\) Method

Moving Average Envelope: a moving average with one band a fixed percentage above it and one a fixed percentage below\. The bands keep a constant proportional distance from the average, so price reaching a band reads as stretched relative to its recent mean, and a move beyond one as unusual strength or weakness\.

```csharp
public static TechnicalAnalysis.Functions.MaEnvResult MaEnv(int startIdx, int endIdx, double[] real, int timePeriod=20, double percentUp=10.0, double percentDn=10.0, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input data series\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Periods of the moving average \(default 20; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).percentUp'></a>

`percentUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average added to form the upper band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).percentDn'></a>

`percentDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average subtracted to form the lower band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving\-average type for the middle band \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[MaEnvResult](MaEnvResult.md 'TechnicalAnalysis\.Functions\.MaEnvResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.MaEnv\(int, int, float\[\], int, double, double, MAType\) Method

Moving Average Envelope: a moving average with one band a fixed percentage above it and one a fixed percentage below\. The bands keep a constant proportional distance from the average, so price reaching a band reads as stretched relative to its recent mean, and a move beyond one as unusual strength or weakness\.

```csharp
public static TechnicalAnalysis.Functions.MaEnvResult MaEnv(int startIdx, int endIdx, float[] real, int timePeriod=20, double percentUp=10.0, double percentDn=10.0, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input data series\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Periods of the moving average \(default 20; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).percentUp'></a>

`percentUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average added to form the upper band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).percentDn'></a>

`percentDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average subtracted to form the lower band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,float[],int,double,double,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving\-average type for the middle band \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[MaEnvResult](MaEnvResult.md 'TechnicalAnalysis\.Functions\.MaEnvResult')  
The values, from the bar `BegIdx`\.