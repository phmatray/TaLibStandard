#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Cti Method

| Overloads | |
| :--- | :--- |
| [Cti\(double\[\], int\)](TAMath.Cti.md#TechnicalAnalysis.Functions.TAMath.Cti(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cti\(double\[\], int\)') | John F\. Ehlers' Correlation Trend Indicator: the Pearson correlation of the last `timePeriod` closes against a straight line of positive slope\. Bounded in \-1\.\.\+1 by construction — `+1` is a perfectly linear uptrend, `-1` a perfectly linear downtrend, `0` no linear trend\. Trend strength and direction in one bounded number, with no smoothing, no recursion and no filter coefficients\. Arithmetically it is [CORREL](https://ta-lib.org/functions/correl 'https://ta\-lib\.org/functions/correl') of the series against a ramp, with the ramp side collapsed to closed\-form constants\. |
| [Cti\(int, int, double\[\], int\)](TAMath.Cti.md#TechnicalAnalysis.Functions.TAMath.Cti(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cti\(int, int, double\[\], int\)') | John F\. Ehlers' Correlation Trend Indicator: the Pearson correlation of the last `timePeriod` closes against a straight line of positive slope\. Bounded in \-1\.\.\+1 by construction — `+1` is a perfectly linear uptrend, `-1` a perfectly linear downtrend, `0` no linear trend\. Trend strength and direction in one bounded number, with no smoothing, no recursion and no filter coefficients\. Arithmetically it is [CORREL](https://ta-lib.org/functions/correl 'https://ta\-lib\.org/functions/correl') of the series against a ramp, with the ramp side collapsed to closed\-form constants\. |
| [Cti\(int, int, float\[\], int\)](TAMath.Cti.md#TechnicalAnalysis.Functions.TAMath.Cti(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cti\(int, int, float\[\], int\)') | John F\. Ehlers' Correlation Trend Indicator: the Pearson correlation of the last `timePeriod` closes against a straight line of positive slope\. Bounded in \-1\.\.\+1 by construction — `+1` is a perfectly linear uptrend, `-1` a perfectly linear downtrend, `0` no linear trend\. Trend strength and direction in one bounded number, with no smoothing, no recursion and no filter coefficients\. Arithmetically it is [CORREL](https://ta-lib.org/functions/correl 'https://ta\-lib\.org/functions/correl') of the series against a ramp, with the ramp side collapsed to closed\-form constants\. |

<a name='TechnicalAnalysis.Functions.TAMath.Cti(double[],int)'></a>

## TAMath\.Cti\(double\[\], int\) Method

John F\. Ehlers' Correlation Trend Indicator: the Pearson correlation of the last `timePeriod` closes against a straight line of positive slope\. Bounded in \-1\.\.\+1 by construction — `+1` is a perfectly linear uptrend, `-1` a perfectly linear downtrend, `0` no linear trend\. Trend strength and direction in one bounded number, with no smoothing, no recursion and no filter coefficients\. Arithmetically it is [CORREL](https://ta-lib.org/functions/correl 'https://ta\-lib\.org/functions/correl') of the series against a ramp, with the ramp side collapsed to closed\-form constants\.

```csharp
public static TechnicalAnalysis.Functions.CtiResult Cti(double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cti(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure the trend of\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values correlated against the ramp \(default 20; range 2\.\.100000\)\.

#### Returns
[CtiResult](CtiResult.md 'TechnicalAnalysis\.Functions\.CtiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,double[],int)'></a>

## TAMath\.Cti\(int, int, double\[\], int\) Method

John F\. Ehlers' Correlation Trend Indicator: the Pearson correlation of the last `timePeriod` closes against a straight line of positive slope\. Bounded in \-1\.\.\+1 by construction — `+1` is a perfectly linear uptrend, `-1` a perfectly linear downtrend, `0` no linear trend\. Trend strength and direction in one bounded number, with no smoothing, no recursion and no filter coefficients\. Arithmetically it is [CORREL](https://ta-lib.org/functions/correl 'https://ta\-lib\.org/functions/correl') of the series against a ramp, with the ramp side collapsed to closed\-form constants\.

```csharp
public static TechnicalAnalysis.Functions.CtiResult Cti(int startIdx, int endIdx, double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure the trend of\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values correlated against the ramp \(default 20; range 2\.\.100000\)\.

#### Returns
[CtiResult](CtiResult.md 'TechnicalAnalysis\.Functions\.CtiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,float[],int)'></a>

## TAMath\.Cti\(int, int, float\[\], int\) Method

John F\. Ehlers' Correlation Trend Indicator: the Pearson correlation of the last `timePeriod` closes against a straight line of positive slope\. Bounded in \-1\.\.\+1 by construction — `+1` is a perfectly linear uptrend, `-1` a perfectly linear downtrend, `0` no linear trend\. Trend strength and direction in one bounded number, with no smoothing, no recursion and no filter coefficients\. Arithmetically it is [CORREL](https://ta-lib.org/functions/correl 'https://ta\-lib\.org/functions/correl') of the series against a ramp, with the ramp side collapsed to closed\-form constants\.

```csharp
public static TechnicalAnalysis.Functions.CtiResult Cti(int startIdx, int endIdx, float[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure the trend of\.

<a name='TechnicalAnalysis.Functions.TAMath.Cti(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values correlated against the ramp \(default 20; range 2\.\.100000\)\.

#### Returns
[CtiResult](CtiResult.md 'TechnicalAnalysis\.Functions\.CtiResult')  
The values, from the bar `BegIdx`\.