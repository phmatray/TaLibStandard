#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Skew Method

| Overloads | |
| :--- | :--- |
| [Skew\(double\[\], int\)](TAMath.Skew.md#TechnicalAnalysis.Functions.TAMath.Skew(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Skew\(double\[\], int\)') | An estimate, from the trailing window, of the skewness of the distribution its values come from: the third standardised moment\. An asymmetry measure: above 0 the distribution has a longer tail above its mean, below 0 a longer tail below it, and a symmetric window reads 0\. The companion to [KURTOSIS](https://ta-lib.org/functions/kurtosis 'https://ta\-lib\.org/functions/kurtosis'), [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\. |
| [Skew\(int, int, double\[\], int\)](TAMath.Skew.md#TechnicalAnalysis.Functions.TAMath.Skew(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Skew\(int, int, double\[\], int\)') | An estimate, from the trailing window, of the skewness of the distribution its values come from: the third standardised moment\. An asymmetry measure: above 0 the distribution has a longer tail above its mean, below 0 a longer tail below it, and a symmetric window reads 0\. The companion to [KURTOSIS](https://ta-lib.org/functions/kurtosis 'https://ta\-lib\.org/functions/kurtosis'), [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\. |
| [Skew\(int, int, float\[\], int\)](TAMath.Skew.md#TechnicalAnalysis.Functions.TAMath.Skew(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Skew\(int, int, float\[\], int\)') | An estimate, from the trailing window, of the skewness of the distribution its values come from: the third standardised moment\. An asymmetry measure: above 0 the distribution has a longer tail above its mean, below 0 a longer tail below it, and a symmetric window reads 0\. The companion to [KURTOSIS](https://ta-lib.org/functions/kurtosis 'https://ta\-lib\.org/functions/kurtosis'), [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\. |

<a name='TechnicalAnalysis.Functions.TAMath.Skew(double[],int)'></a>

## TAMath\.Skew\(double\[\], int\) Method

An estimate, from the trailing window, of the skewness of the distribution its values come from: the third standardised moment\. An asymmetry measure: above 0 the distribution has a longer tail above its mean, below 0 a longer tail below it, and a symmetric window reads 0\. The companion to [KURTOSIS](https://ta-lib.org/functions/kurtosis 'https://ta\-lib\.org/functions/kurtosis'), [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\.

```csharp
public static TechnicalAnalysis.Functions.SkewResult Skew(double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Skew(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 3\.\.100000\)\.

#### Returns
[SkewResult](SkewResult.md 'TechnicalAnalysis\.Functions\.SkewResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,double[],int)'></a>

## TAMath\.Skew\(int, int, double\[\], int\) Method

An estimate, from the trailing window, of the skewness of the distribution its values come from: the third standardised moment\. An asymmetry measure: above 0 the distribution has a longer tail above its mean, below 0 a longer tail below it, and a symmetric window reads 0\. The companion to [KURTOSIS](https://ta-lib.org/functions/kurtosis 'https://ta\-lib\.org/functions/kurtosis'), [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\.

```csharp
public static TechnicalAnalysis.Functions.SkewResult Skew(int startIdx, int endIdx, double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 3\.\.100000\)\.

#### Returns
[SkewResult](SkewResult.md 'TechnicalAnalysis\.Functions\.SkewResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,float[],int)'></a>

## TAMath\.Skew\(int, int, float\[\], int\) Method

An estimate, from the trailing window, of the skewness of the distribution its values come from: the third standardised moment\. An asymmetry measure: above 0 the distribution has a longer tail above its mean, below 0 a longer tail below it, and a symmetric window reads 0\. The companion to [KURTOSIS](https://ta-lib.org/functions/kurtosis 'https://ta\-lib\.org/functions/kurtosis'), [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\.

```csharp
public static TechnicalAnalysis.Functions.SkewResult Skew(int startIdx, int endIdx, float[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Skew(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 3\.\.100000\)\.

#### Returns
[SkewResult](SkewResult.md 'TechnicalAnalysis\.Functions\.SkewResult')  
The values, from the bar `BegIdx`\.