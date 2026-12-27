#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Kurtosis Method

| Overloads | |
| :--- | :--- |
| [Kurtosis\(double\[\], int\)](TAMath.Kurtosis.md#TechnicalAnalysis.Functions.TAMath.Kurtosis(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Kurtosis\(double\[\], int\)') | An estimate, from the trailing window, of the excess kurtosis of the distribution its values come from: the fourth standardised moment minus 3, so a normal distribution reads 0\. A tail\-weight measure: above 0 the distribution has heavier tails than a normal one with the same variance, below 0 lighter ones\. The companion to the shipped [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\. |
| [Kurtosis\(int, int, double\[\], int\)](TAMath.Kurtosis.md#TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Kurtosis\(int, int, double\[\], int\)') | An estimate, from the trailing window, of the excess kurtosis of the distribution its values come from: the fourth standardised moment minus 3, so a normal distribution reads 0\. A tail\-weight measure: above 0 the distribution has heavier tails than a normal one with the same variance, below 0 lighter ones\. The companion to the shipped [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\. |
| [Kurtosis\(int, int, float\[\], int\)](TAMath.Kurtosis.md#TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Kurtosis\(int, int, float\[\], int\)') | An estimate, from the trailing window, of the excess kurtosis of the distribution its values come from: the fourth standardised moment minus 3, so a normal distribution reads 0\. A tail\-weight measure: above 0 the distribution has heavier tails than a normal one with the same variance, below 0 lighter ones\. The companion to the shipped [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\. |

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(double[],int)'></a>

## TAMath\.Kurtosis\(double\[\], int\) Method

An estimate, from the trailing window, of the excess kurtosis of the distribution its values come from: the fourth standardised moment minus 3, so a normal distribution reads 0\. A tail\-weight measure: above 0 the distribution has heavier tails than a normal one with the same variance, below 0 lighter ones\. The companion to the shipped [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\.

```csharp
public static TechnicalAnalysis.Functions.KurtosisResult Kurtosis(double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 4\.\.10000\)\.

#### Returns
[KurtosisResult](KurtosisResult.md 'TechnicalAnalysis\.Functions\.KurtosisResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,double[],int)'></a>

## TAMath\.Kurtosis\(int, int, double\[\], int\) Method

An estimate, from the trailing window, of the excess kurtosis of the distribution its values come from: the fourth standardised moment minus 3, so a normal distribution reads 0\. A tail\-weight measure: above 0 the distribution has heavier tails than a normal one with the same variance, below 0 lighter ones\. The companion to the shipped [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\.

```csharp
public static TechnicalAnalysis.Functions.KurtosisResult Kurtosis(int startIdx, int endIdx, double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 4\.\.10000\)\.

#### Returns
[KurtosisResult](KurtosisResult.md 'TechnicalAnalysis\.Functions\.KurtosisResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,float[],int)'></a>

## TAMath\.Kurtosis\(int, int, float\[\], int\) Method

An estimate, from the trailing window, of the excess kurtosis of the distribution its values come from: the fourth standardised moment minus 3, so a normal distribution reads 0\. A tail\-weight measure: above 0 the distribution has heavier tails than a normal one with the same variance, below 0 lighter ones\. The companion to the shipped [VAR](https://ta-lib.org/functions/var 'https://ta\-lib\.org/functions/var') and [STDDEV](https://ta-lib.org/functions/stddev 'https://ta\-lib\.org/functions/stddev') in the same group\.

```csharp
public static TechnicalAnalysis.Functions.KurtosisResult Kurtosis(int startIdx, int endIdx, float[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 4\.\.10000\)\.

#### Returns
[KurtosisResult](KurtosisResult.md 'TechnicalAnalysis\.Functions\.KurtosisResult')  
The values, from the bar `BegIdx`\.